using System.Net.Sockets;
using System.Text;

namespace ChatOrtak;

/// <summary>
/// Sunucuya TcpClient ile bağlanan sohbet istemcisi. Gelen mesajlar arka planda sürekli
/// okunur ve olaylar (event) ile bildirilir. Olaylar arka plan iş parçacığından gelir;
/// form bunları kendi iş parçacığına aktarmalıdır.
/// </summary>
public sealed class SohbetIstemcisi
{
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    private static readonly TimeSpan BaglantiZamanAsimi = TimeSpan.FromSeconds(5);

    private readonly SemaphoreSlim _yazmaKilidi = new(1, 1);
    private TcpClient? _tcp;
    private StreamReader? _okuyucu;
    private StreamWriter? _yazici;
    private CancellationTokenSource? _iptal;
    private int _kesildiBildirildi;

    // Bağlantıyı kullanıcı kendisi kestiyse, kopma sebebi buna göre gösterilir
    private volatile bool _kullaniciKesti;

    public bool Bagli { get; private set; }

    public string? KullaniciAdi { get; private set; }

    public string? SunucuAdresi { get; private set; }

    public event EventHandler<Mesaj>? MesajAlindi;
    public event EventHandler<IReadOnlyList<string>>? KullanicilarGuncellendi;

    /// <summary>Bağlantı kesildiğinde (kullanıcı, sunucu veya ağ hatası) bir kez tetiklenir; parametre sebeptir.</summary>
    public event EventHandler<string>? BaglantiKesildi;

    /// <summary>Sunucuya bağlanır ve kullanıcı adıyla katılır.</summary>
    /// <exception cref="ArgumentException">Bilgiler eksik veya hatalıysa.</exception>
    /// <exception cref="SohbetBaglantiException">Bağlantı kurulamazsa veya sunucu reddederse.</exception>
    public async Task BaglanAsync(string sunucu, int port, string kullaniciAdi)
    {
        if (Bagli)
        {
            throw new InvalidOperationException("Zaten bağlısınız.");
        }

        if (string.IsNullOrWhiteSpace(sunucu))
        {
            throw new ArgumentException("Sunucu adresi boş olamaz.", nameof(sunucu));
        }

        if (string.IsNullOrWhiteSpace(kullaniciAdi))
        {
            throw new ArgumentException("Kullanıcı adı boş olamaz.", nameof(kullaniciAdi));
        }

        kullaniciAdi = kullaniciAdi.Trim();
        if (kullaniciAdi.Length > Bilgi.MaksimumKullaniciAdiUzunlugu)
        {
            throw new ArgumentException($"Kullanıcı adı en fazla {Bilgi.MaksimumKullaniciAdiUzunlugu} karakter olabilir.", nameof(kullaniciAdi));
        }

        var tcp = new TcpClient();
        try
        {
            using (var zamanAsimi = new CancellationTokenSource(BaglantiZamanAsimi))
            {
                await tcp.ConnectAsync(sunucu.Trim(), port, zamanAsimi.Token).ConfigureAwait(false);
            }

            NetworkStream akis = tcp.GetStream();
            var okuyucu = new StreamReader(akis, Utf8);
            var yazici = new StreamWriter(akis, Utf8) { AutoFlush = true, NewLine = "\n" };

            await yazici.WriteLineAsync(new Mesaj { Tur = MesajTuru.Katil, Gonderen = kullaniciAdi }.Serilestir())
                .ConfigureAwait(false);

            Mesaj? cevap;
            using (var zamanAsimi = new CancellationTokenSource(BaglantiZamanAsimi))
            {
                cevap = Mesaj.Coz(await okuyucu.ReadLineAsync(zamanAsimi.Token).ConfigureAwait(false));
            }

            if (cevap?.Tur == MesajTuru.KatilimRed)
            {
                throw new SohbetBaglantiException($"Sunucu bağlantıyı reddetti: {cevap.Icerik}");
            }

            if (cevap?.Tur != MesajTuru.KatilimOnay)
            {
                throw new SohbetBaglantiException("Sunucudan beklenmeyen bir yanıt geldi.");
            }

            _tcp = tcp;
            _okuyucu = okuyucu;
            _yazici = yazici;
            _iptal = new CancellationTokenSource();
            _kesildiBildirildi = 0;
            _kullaniciKesti = false;
            KullaniciAdi = kullaniciAdi;
            SunucuAdresi = $"{sunucu.Trim()}:{port}";
            Bagli = true;

            MesajAlindi?.Invoke(this, cevap);
            KullanicilarGuncellendi?.Invoke(this, cevap.Kullanicilar ?? new List<string>());

            _ = OkumaDongusuAsync(_iptal.Token);
        }
        catch (OperationCanceledException)
        {
            tcp.Dispose();
            throw new SohbetBaglantiException($"Sunucu {BaglantiZamanAsimi.TotalSeconds:0} saniye içinde yanıt vermedi. Adres ve portu kontrol edin.");
        }
        catch (SocketException ex)
        {
            tcp.Dispose();
            throw new SohbetBaglantiException(SoketHatasiAciklamasi(ex), ex);
        }
        catch (IOException ex)
        {
            tcp.Dispose();
            throw new SohbetBaglantiException("Bağlantı kurulurken kesildi.", ex);
        }
        catch (SohbetBaglantiException)
        {
            tcp.Dispose();
            throw;
        }
    }

    /// <summary>Mesaj gönderir. Alıcı verilirse özel mesaj olur.</summary>
    /// <exception cref="SohbetBaglantiException">Bağlantı yoksa veya gönderim başarısızsa.</exception>
    public async Task MesajGonderAsync(string icerik, string? alici = null)
    {
        if (!Bagli || _yazici is null)
        {
            throw new SohbetBaglantiException("Sunucuya bağlı değilsiniz.");
        }

        if (string.IsNullOrWhiteSpace(icerik))
        {
            return;
        }

        var mesaj = new Mesaj
        {
            Tur = alici is null ? MesajTuru.Sohbet : MesajTuru.Ozel,
            Gonderen = KullaniciAdi!,
            Alici = alici,
            Icerik = icerik.Trim()
        };

        try
        {
            await YazAsync(mesaj).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
        {
            throw new SohbetBaglantiException("Mesaj gönderilemedi, sunucu bağlantısı kopmuş olabilir.", ex);
        }
    }

    /// <summary>Sunucuya ayrıldığını bildirip bağlantıyı kapatır.</summary>
    public async Task BaglantiyiKesAsync()
    {
        if (!Bagli)
        {
            return;
        }

        _kullaniciKesti = true;
        try
        {
            await YazAsync(new Mesaj { Tur = MesajTuru.Ayril, Gonderen = KullaniciAdi! }).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
        {
            // bağlantı zaten kopmuşsa sorun değil
        }

        BaglantiyiKapat("Bağlantıyı siz kestiniz.");
    }

    private async Task OkumaDongusuAsync(CancellationToken token)
    {
        string sebep = "Sunucu bağlantıyı kapattı.";
        try
        {
            while (!token.IsCancellationRequested)
            {
                string? satir = await _okuyucu!.ReadLineAsync(token).ConfigureAwait(false);
                if (satir is null)
                {
                    break; // sunucu bağlantıyı kapattı
                }

                Mesaj? mesaj = Mesaj.Coz(satir);
                if (mesaj is null)
                {
                    continue;
                }

                if (mesaj.Tur == MesajTuru.KullaniciListesi)
                {
                    KullanicilarGuncellendi?.Invoke(this, mesaj.Kullanicilar ?? new List<string>());
                }
                else if (mesaj.Tur == MesajTuru.SunucuKapaniyor)
                {
                    sebep = "Sunucu kapatıldı.";
                    break;
                }
                else
                {
                    MesajAlindi?.Invoke(this, mesaj);
                }
            }
        }
        catch (OperationCanceledException)
        {
            sebep = "Bağlantıyı siz kestiniz.";
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
        {
            sebep = "Sunucuyla bağlantı koptu.";
        }

        BaglantiyiKapat(_kullaniciKesti ? "Bağlantıyı siz kestiniz." : sebep);
    }

    private async Task YazAsync(Mesaj mesaj)
    {
        await _yazmaKilidi.WaitAsync().ConfigureAwait(false);
        try
        {
            await _yazici!.WriteLineAsync(mesaj.Serilestir()).ConfigureAwait(false);
        }
        finally
        {
            _yazmaKilidi.Release();
        }
    }

    /// <summary>Kaynakları kapatır ve BaglantiKesildi olayını yalnızca bir kez tetikler.</summary>
    private void BaglantiyiKapat(string sebep)
    {
        if (Interlocked.Exchange(ref _kesildiBildirildi, 1) == 1)
        {
            return;
        }

        Bagli = false;
        _iptal?.Cancel();
        try
        {
            _tcp?.Close();
        }
        catch (Exception)
        {
        }

        BaglantiKesildi?.Invoke(this, sebep);
    }

    private static string SoketHatasiAciklamasi(SocketException ex) => ex.SocketErrorCode switch
    {
        SocketError.ConnectionRefused => "Sunucuya bağlanılamadı. Sunucu çalışıyor mu? Adres ve portu kontrol edin.",
        SocketError.HostNotFound or SocketError.NoData => "Sunucu adresi bulunamadı.",
        SocketError.TimedOut => "Sunucu yanıt vermedi (zaman aşımı).",
        SocketError.NetworkUnreachable or SocketError.HostUnreachable => "Sunucuya ağ üzerinden ulaşılamıyor.",
        _ => $"Bağlantı hatası: {ex.Message}"
    };
}
