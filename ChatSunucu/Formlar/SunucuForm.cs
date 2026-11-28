using System.Net.Sockets;
using System.Text;
using ChatOrtak;

namespace ChatSunucu.Formlar;

/// <summary>
/// Sunucu penceresi: sunucuyu başlatır/durdurur, bağlı istemcileri listeler ve günlüğü gösterir.
/// Sunucu olayları arka plan iş parçacıklarından geldiği için arayüz güncellemeleri
/// <see cref="ArayuzdeCalistir"/> ile formun kendi iş parçacığına aktarılır.
/// </summary>
public partial class SunucuForm : Form
{
    private readonly SohbetSunucusu _sunucu = new();
    private readonly StringBuilder _gunlukMetni = new();
    private bool _kapatiliyor;

    public SunucuForm()
    {
        InitializeComponent();

        nudPort.Value = Bilgi.VarsayilanPort;

        _sunucu.Gunluk += (_, metin) => ArayuzdeCalistir(() => GunlugeYaz(metin, GunlukRengi(metin)));
        _sunucu.IstemciBaglandi += (_, _) => ArayuzdeCalistir(IstemciListesiniYenile);
        _sunucu.IstemciAyrildi += (_, _) => ArayuzdeCalistir(IstemciListesiniYenile);
        _sunucu.MesajIletildi += (_, mesaj) => ArayuzdeCalistir(() =>
        {
            // Özel mesajların içeriği sunucu günlüğüne yazılmaz, sadece kimden kime gittiği görünür
            if (mesaj.Tur == MesajTuru.Ozel)
            {
                GunlugeYaz($"{mesaj.Gonderen} → {mesaj.Alici}: (özel mesaj)", Color.MediumPurple);
            }
            else
            {
                GunlugeYaz($"{mesaj.Gonderen}: {mesaj.Icerik}", Color.Black);
            }

            IstemciListesiniYenile();
        });

        DurumuGoster();
    }

    /// <summary>Arka plan iş parçacığından gelen işi arayüz iş parçacığında çalıştırır.</summary>
    private void ArayuzdeCalistir(Action islem)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        try
        {
            if (InvokeRequired)
            {
                BeginInvoke(islem);
            }
            else
            {
                islem();
            }
        }
        catch (InvalidOperationException)
        {
            // Form kapanırken gelen olaylar yok sayılır
        }
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            _sunucu.Baslat((int)nudPort.Value, sadeceYerel: !chkYerelAg.Checked);
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
        {
            MessageBox.Show(this, $"{nudPort.Value} portu başka bir program tarafından kullanılıyor.\nFarklı bir port seçin.",
                "Port Kullanımda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (SocketException ex)
        {
            MessageBox.Show(this, $"Sunucu başlatılamadı:\n{ex.Message}", "Sunucu Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        DurumuGoster();
    }

    private async void BtnDurdur_Click(object? sender, EventArgs e)
    {
        btnDurdur.Enabled = false;
        await _sunucu.DurdurAsync();
        IstemciListesiniYenile();
        DurumuGoster();
    }

    private async void BtnDuyuru_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDuyuru.Text))
        {
            return;
        }

        await _sunucu.DuyuruGonderAsync(txtDuyuru.Text);
        txtDuyuru.Clear();
        txtDuyuru.Focus();
    }

    private void TxtDuyuru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnDuyuru_Click(sender, EventArgs.Empty);
        }
    }

    private void BtnGunlukKaydet_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Sunucu Günlüğünü Kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sunucu-gunlugu-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, _gunlukMetni.ToString(), Encoding.UTF8);
            GunlugeYaz($"Günlük kaydedildi: {dialog.FileName}", Color.DimGray);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Dosya yazılamadı:\n{ex.Message}", "Kayıt Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Sunucu çalışıyorsa önce istemcilere haber verip kapatır, sonra pencereyi kapatır.</summary>
    private async void SunucuForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_sunucu.Calisiyor || _kapatiliyor)
        {
            return;
        }

        e.Cancel = true;
        _kapatiliyor = true;
        await _sunucu.DurdurAsync();
        Close();
    }

    private void IstemciListesiniYenile()
    {
        IReadOnlyList<BagliIstemci> istemciler = _sunucu.Calisiyor ? _sunucu.Istemciler : Array.Empty<BagliIstemci>();

        lvIstemciler.BeginUpdate();
        lvIstemciler.Items.Clear();
        foreach (BagliIstemci istemci in istemciler)
        {
            lvIstemciler.Items.Add(new ListViewItem(new[]
            {
                istemci.KullaniciAdi ?? "?",
                istemci.Adres,
                istemci.BaglanmaZamani.ToString("HH:mm:ss"),
                istemci.MesajSayisi.ToString()
            }));
        }

        lvIstemciler.EndUpdate();
        grpIstemciler.Text = $"Bağlı İstemciler ({istemciler.Count})";
    }

    private void DurumuGoster()
    {
        bool calisiyor = _sunucu.Calisiyor;

        btnBaslat.Enabled = !calisiyor;
        btnDurdur.Enabled = calisiyor;
        nudPort.Enabled = !calisiyor;
        chkYerelAg.Enabled = !calisiyor;
        txtDuyuru.Enabled = calisiyor;
        btnDuyuru.Enabled = calisiyor;

        lblDurum.Text = calisiyor ? $"●  Çalışıyor (port {_sunucu.Port})" : "■  Durduruldu";
        lblDurum.BackColor = calisiyor ? Color.SeaGreen : Color.DimGray;

        if (!calisiyor)
        {
            lblAdresler.Text = "Sunucu çalışmıyor.";
        }
        else if (_sunucu.SadeceYerel)
        {
            lblAdresler.Text = $"Sadece bu bilgisayardan bağlanılabilir: 127.0.0.1:{_sunucu.Port}";
        }
        else
        {
            List<string> ipler = SohbetSunucusu.YerelIpAdresleri();
            string adresler = ipler.Count > 0
                ? string.Join(", ", ipler.Select(ip => $"{ip}:{_sunucu.Port}"))
                : "bulunamadı";
            lblAdresler.Text = $"Bu bilgisayar: 127.0.0.1:{_sunucu.Port}   •   Yerel ağdaki diğer bilgisayarlar: {adresler}";
        }
    }

    private void GunlugeYaz(string metin, Color renk)
    {
        string satir = $"[{DateTime.Now:HH:mm:ss}] {metin}";
        _gunlukMetni.AppendLine(satir);

        rtbGunluk.SelectionStart = rtbGunluk.TextLength;
        rtbGunluk.SelectionLength = 0;
        rtbGunluk.SelectionColor = renk;
        rtbGunluk.AppendText(satir + Environment.NewLine);
        rtbGunluk.ScrollToCaret();
    }

    private static Color GunlukRengi(string metin)
    {
        if (metin.Contains("bağlandı"))
        {
            return Color.SeaGreen;
        }

        if (metin.Contains("ayrıldı"))
        {
            return Color.DarkOrange;
        }

        if (metin.Contains("reddedildi") || metin.Contains("hata", StringComparison.OrdinalIgnoreCase))
        {
            return Color.Firebrick;
        }

        return Color.DimGray;
    }
}
