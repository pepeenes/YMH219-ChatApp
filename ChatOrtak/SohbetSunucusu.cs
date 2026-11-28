using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace ChatOrtak;

/// <summary>
/// TcpListener ile istemcileri kabul eden ve mesajları dağıtan sohbet sunucusu.
/// Her istemci kendi asenkron görevinde (Task) dinlenir; böylece aynı anda birden fazla
/// istemci aynı odada sohbet edebilir. Olaylar arka plan iş parçacığından tetiklenir,
/// arayüz bu olayları kendi iş parçacığına aktarmalıdır (Invoke).
/// </summary>
public sealed class SohbetSunucusu
{
    private readonly ConcurrentDictionary<string, BagliIstemci> _istemciler = new(StringComparer.CurrentCultureIgnoreCase);
    private TcpListener? _dinleyici;
    private CancellationTokenSource? _iptal;
    private Task? _kabulGorevi;

    public bool Calisiyor { get; private set; }

    public int Port { get; private set; }

    /// <summary>true ise sadece bu bilgisayardan (127.0.0.1) bağlantı kabul edilir.</summary>
    public bool SadeceYerel { get; private set; }

    public IReadOnlyList<BagliIstemci> Istemciler =>
        _istemciler.Values.OrderBy(i => i.BaglanmaZamani).ToList();

    public event EventHandler<BagliIstemci>? IstemciBaglandi;
    public event EventHandler<BagliIstemci>? IstemciAyrildi;

    /// <summary>Bir sohbet veya özel mesaj iletildiğinde tetiklenir.</summary>
    public event EventHandler<Mesaj>? MesajIletildi;

    /// <summary>Sunucu günlüğüne yazılacak bilgi satırları.</summary>
    public event EventHandler<string>? Gunluk;

    /// <summary>Sunucuyu başlatır.</summary>
    /// <exception cref="SocketException">Port kullanımdaysa.</exception>
    public void Baslat(int port, bool sadeceYerel = false)
    {
        if (Calisiyor)
        {
            throw new InvalidOperationException("Sunucu zaten çalışıyor.");
        }

        if (port is < IPEndPoint.MinPort + 1 or > IPEndPoint.MaxPort)
        {
            throw new ArgumentOutOfRangeException(nameof(port), "Port 1-65535 arasında olmalıdır.");
        }

        var dinleyici = new TcpListener(sadeceYerel ? IPAddress.Loopback : IPAddress.Any, port);
        dinleyici.Start(); // port doluysa SocketException fırlatır

        _dinleyici = dinleyici;
        _iptal = new CancellationTokenSource();
        Port = port;
        SadeceYerel = sadeceYerel;
        Calisiyor = true;
        _kabulGorevi = KabulDongusuAsync(_iptal.Token);

        GunlukYaz(sadeceYerel
            ? $"Sunucu başlatıldı. Sadece bu bilgisayardan bağlantı kabul ediliyor (127.0.0.1:{port})."
            : $"Sunucu başlatıldı. Port {port} dinleniyor.");
    }

    /// <summary>Tüm istemcilere haber verip sunucuyu kapatır.</summary>
    public async Task DurdurAsync()
    {
        if (!Calisiyor)
        {
            return;
        }

        Calisiyor = false;
        await HerkeseGonderAsync(new Mesaj
        {
            Tur = MesajTuru.SunucuKapaniyor,
            Gonderen = Bilgi.SunucuAdi,
            Icerik = "Sunucu kapatıldı."
        }).ConfigureAwait(false);

        _iptal?.Cancel();
        _dinleyici?.Stop();

        foreach (BagliIstemci istemci in _istemciler.Values)
        {
            istemci.Kapat();
        }

        if (_kabulGorevi is not null)
        {
            try
            {
                await _kabulGorevi.ConfigureAwait(false);
            }
            catch (Exception)
            {
                // kapanırken oluşan hatalar önemsiz
            }
        }

        _istemciler.Clear();
        GunlukYaz("Sunucu durduruldu.");
    }

    /// <summary>Sunucu yöneticisinin tüm kullanıcılara duyuru göndermesi.</summary>
    public async Task DuyuruGonderAsync(string metin)
    {
        if (!Calisiyor || string.IsNullOrWhiteSpace(metin))
        {
            return;
        }

        await HerkeseGonderAsync(Mesaj.Sistem($"[Duyuru] {metin.Trim()}")).ConfigureAwait(false);
        GunlukYaz($"Duyuru gönderildi: {metin.Trim()}");
    }

    /// <summary>Bilgisayarın yerel ağdaki IPv4 adresleri (istemcilerin bağlanacağı adres).</summary>
    public static List<string> YerelIpAdresleri()
    {
        try
        {
            return Dns.GetHostAddresses(Dns.GetHostName())
                .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                .Select(a => a.ToString())
                .Distinct()
                .ToList();
        }
        catch (SocketException)
        {
            return new List<string>();
        }
    }

    private async Task KabulDongusuAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            TcpClient tcp;
            try
            {
                tcp = await _dinleyici!.AcceptTcpClientAsync(token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException ex)
            {
                if (token.IsCancellationRequested)
                {
                    break;
                }

                GunlukYaz($"Bağlantı kabul edilirken hata: {ex.Message}");
                continue;
            }

            // Her istemci ayrı bir görevde dinlenir; kabul döngüsü beklemeden devam eder
            _ = IstemciyiYonetAsync(tcp, token);
        }
    }

    private async Task IstemciyiYonetAsync(TcpClient tcp, CancellationToken token)
    {
        var istemci = new BagliIstemci(tcp);
        bool listeyeEklendi = false;

        try
        {
            // 1) İlk mesaj 10 saniye içinde "Katil" olmalı
            Mesaj? ilk;
            using (var zamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                zamanAsimi.CancelAfter(TimeSpan.FromSeconds(10));
                ilk = await istemci.OkuAsync(zamanAsimi.Token).ConfigureAwait(false);
            }

            string? hata = KatilimHatasi(ilk);
            string ad = ilk?.Gonderen.Trim() ?? string.Empty;

            if (hata is null)
            {
                istemci.KullaniciAdi = ad;
                listeyeEklendi = _istemciler.TryAdd(ad, istemci);
                if (!listeyeEklendi)
                {
                    hata = $"\"{ad}\" kullanıcı adı şu anda kullanılıyor.";
                }
            }

            if (hata is not null)
            {
                await istemci.GonderAsync(new Mesaj { Tur = MesajTuru.KatilimRed, Gonderen = Bilgi.SunucuAdi, Icerik = hata })
                    .ConfigureAwait(false);
                GunlukYaz($"{istemci.Adres} bağlantısı reddedildi: {hata}");
                return;
            }

            await istemci.GonderAsync(new Mesaj
            {
                Tur = MesajTuru.KatilimOnay,
                Gonderen = Bilgi.SunucuAdi,
                Icerik = $"Hoş geldin {ad}! Sohbete katıldın.",
                Kullanicilar = KullaniciAdlari()
            }).ConfigureAwait(false);

            GunlukYaz($"{ad} bağlandı ({istemci.Adres}).");
            IstemciBaglandi?.Invoke(this, istemci);
            await HerkeseGonderAsync(Mesaj.Sistem($"{ad} sohbete katıldı."), haric: istemci).ConfigureAwait(false);
            await KullaniciListesiniYayinlaAsync().ConfigureAwait(false);

            // 2) Mesaj döngüsü
            while (!token.IsCancellationRequested)
            {
                Mesaj? gelen = await istemci.OkuAsync(token).ConfigureAwait(false);
                if (gelen is null || gelen.Tur == MesajTuru.Ayril)
                {
                    break;
                }

                await MesajiIsleAsync(istemci, gelen).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // zaman aşımı veya sunucu kapanıyor
        }
        catch (IOException)
        {
            // istemci bağlantısı koptu
        }
        catch (ObjectDisposedException)
        {
        }
        catch (SocketException)
        {
        }
        finally
        {
            istemci.Kapat();

            if (listeyeEklendi && _istemciler.TryRemove(new KeyValuePair<string, BagliIstemci>(istemci.KullaniciAdi!, istemci)))
            {
                GunlukYaz($"{istemci.KullaniciAdi} ayrıldı.");
                IstemciAyrildi?.Invoke(this, istemci);

                if (Calisiyor)
                {
                    await HerkeseGonderAsync(Mesaj.Sistem($"{istemci.KullaniciAdi} sohbetten ayrıldı.")).ConfigureAwait(false);
                    await KullaniciListesiniYayinlaAsync().ConfigureAwait(false);
                }
            }
        }
    }

    private async Task MesajiIsleAsync(BagliIstemci gonderen, Mesaj gelen)
    {
        string icerik = gelen.Icerik.Trim();
        if (icerik.Length == 0)
        {
            return;
        }

        if (icerik.Length > Bilgi.MaksimumMesajUzunlugu)
        {
            icerik = icerik[..Bilgi.MaksimumMesajUzunlugu];
        }

        string ad = gonderen.KullaniciAdi!;

        if (gelen.Tur == MesajTuru.Sohbet)
        {
            gonderen.MesajSayisiniArtir();
            var mesaj = new Mesaj { Tur = MesajTuru.Sohbet, Gonderen = ad, Icerik = icerik, Zaman = DateTime.Now };
            MesajIletildi?.Invoke(this, mesaj);
            await HerkeseGonderAsync(mesaj).ConfigureAwait(false); // gönderene de geri gider (iletildi onayı)
        }
        else if (gelen.Tur == MesajTuru.Ozel)
        {
            if (string.IsNullOrWhiteSpace(gelen.Alici) || !_istemciler.TryGetValue(gelen.Alici, out BagliIstemci? alici))
            {
                await GuvenliGonderAsync(gonderen, Mesaj.Sistem($"\"{gelen.Alici}\" adlı kullanıcı çevrimiçi değil, özel mesaj iletilemedi."))
                    .ConfigureAwait(false);
                return;
            }

            gonderen.MesajSayisiniArtir();
            var mesaj = new Mesaj { Tur = MesajTuru.Ozel, Gonderen = ad, Alici = alici.KullaniciAdi, Icerik = icerik, Zaman = DateTime.Now };
            MesajIletildi?.Invoke(this, mesaj);
            await GuvenliGonderAsync(alici, mesaj).ConfigureAwait(false);
            if (!ReferenceEquals(alici, gonderen))
            {
                await GuvenliGonderAsync(gonderen, mesaj).ConfigureAwait(false);
            }
        }
    }

    private static string? KatilimHatasi(Mesaj? ilk)
    {
        if (ilk is null || ilk.Tur != MesajTuru.Katil)
        {
            return "Geçersiz katılım isteği.";
        }

        string ad = ilk.Gonderen.Trim();
        if (ad.Length == 0)
        {
            return "Kullanıcı adı boş olamaz.";
        }

        if (ad.Length > Bilgi.MaksimumKullaniciAdiUzunlugu)
        {
            return $"Kullanıcı adı en fazla {Bilgi.MaksimumKullaniciAdiUzunlugu} karakter olabilir.";
        }

        if (ad.Equals(Bilgi.SunucuAdi, StringComparison.CurrentCultureIgnoreCase))
        {
            return "Bu kullanıcı adı ayrılmıştır.";
        }

        return null;
    }

    private List<string> KullaniciAdlari() =>
        _istemciler.Keys.OrderBy(a => a, StringComparer.CurrentCultureIgnoreCase).ToList();

    private Task KullaniciListesiniYayinlaAsync() => HerkeseGonderAsync(new Mesaj
    {
        Tur = MesajTuru.KullaniciListesi,
        Gonderen = Bilgi.SunucuAdi,
        Kullanicilar = KullaniciAdlari()
    });

    private async Task HerkeseGonderAsync(Mesaj mesaj, BagliIstemci? haric = null)
    {
        foreach (BagliIstemci istemci in _istemciler.Values)
        {
            if (!ReferenceEquals(istemci, haric))
            {
                await GuvenliGonderAsync(istemci, mesaj).ConfigureAwait(false);
            }
        }
    }

    /// <summary>Gönderim hatası tek bir istemcinin bağlantısını etkiler, sunucuyu durdurmaz.</summary>
    private static async Task GuvenliGonderAsync(BagliIstemci istemci, Mesaj mesaj)
    {
        try
        {
            await istemci.GonderAsync(mesaj).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException or InvalidOperationException)
        {
            istemci.Kapat(); // okuma görevi bağlantının koptuğunu fark edip istemciyi listeden çıkarır
        }
    }

    private void GunlukYaz(string metin) => Gunluk?.Invoke(this, metin);
}
