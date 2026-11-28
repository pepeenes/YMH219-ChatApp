using System.Text;
using ChatOrtak;

namespace ChatIstemci.Formlar;

/// <summary>
/// Sohbet istemcisi penceresi. Bağlanma, mesaj gönderme ve gelen mesajları gösterme işlemleri
/// <see cref="SohbetIstemcisi"/> ile yapılır. İstemcinin olayları arka plan iş parçacığından
/// geldiği için arayüz güncellemeleri <see cref="ArayuzdeCalistir"/> ile yapılır.
/// </summary>
public partial class IstemciForm : Form
{
    private const string HerkesSecenegi = "Herkes";

    private static readonly Color BenimRengim = Color.FromArgb(25, 110, 190);
    private static readonly Color DigerRengi = Color.FromArgb(30, 30, 30);
    private static readonly Color OzelRengi = Color.FromArgb(140, 60, 170);
    private static readonly Color SistemRengi = Color.Gray;
    private static readonly Color HataRengi = Color.Firebrick;

    private readonly SohbetIstemcisi _istemci = new();

    /// <summary>Ekrana yazılan tüm satırlar; "Geçmişi Kaydet" ile dosyaya yazılır.</summary>
    private readonly List<string> _gecmis = new();

    private bool _baglaniyor;
    private bool _kapatiliyor;

    public IstemciForm()
    {
        InitializeComponent();

        nudPort.Value = Bilgi.VarsayilanPort;
        txtKullanici.MaxLength = Bilgi.MaksimumKullaniciAdiUzunlugu;
        txtMesaj.MaxLength = Bilgi.MaksimumMesajUzunlugu;

        _istemci.MesajAlindi += (_, mesaj) => ArayuzdeCalistir(() => MesajiGoster(mesaj));
        _istemci.KullanicilarGuncellendi += (_, liste) => ArayuzdeCalistir(() => KullanicilariGoster(liste));
        _istemci.BaglantiKesildi += (_, sebep) => ArayuzdeCalistir(() => BaglantiKesildi(sebep));

        KontrolleriGuncelle();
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

    #region Bağlantı

    private async void BtnBaglan_Click(object? sender, EventArgs e)
    {
        if (_istemci.Bagli || _baglaniyor)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(txtKullanici.Text))
        {
            MessageBox.Show(this, "Lütfen bir kullanıcı adı girin.", "Kullanıcı Adı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtKullanici.Focus();
            return;
        }

        _baglaniyor = true;
        KontrolleriGuncelle();
        DurumMesaji($"{txtSunucu.Text}:{nudPort.Value} adresine bağlanılıyor...");

        try
        {
            await _istemci.BaglanAsync(txtSunucu.Text, (int)nudPort.Value, txtKullanici.Text);
            DurumMesaji($"{_istemci.SunucuAdresi} sunucusuna \"{_istemci.KullaniciAdi}\" olarak bağlandınız.");
            Text = $"Chat İstemcisi - {_istemci.KullaniciAdi}";
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DurumMesaji("Bağlanılamadı.");
        }
        catch (SohbetBaglantiException ex)
        {
            SatirEkle(SistemSatiri($"Bağlanılamadı: {ex.Message}"), HataRengi, FontStyle.Italic);
            MessageBox.Show(this, ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DurumMesaji("Bağlanılamadı.");
        }
        finally
        {
            _baglaniyor = false;
            KontrolleriGuncelle();
        }

        if (_istemci.Bagli)
        {
            txtMesaj.Focus();
        }
    }

    private async void BtnKes_Click(object? sender, EventArgs e)
    {
        btnKes.Enabled = false;
        await _istemci.BaglantiyiKesAsync();
    }

    /// <summary>Bağlantı hangi sebeple kesilirse kesilsin (kullanıcı, sunucu, ağ hatası) burası çalışır.</summary>
    private void BaglantiKesildi(string sebep)
    {
        SatirEkle(SistemSatiri($"Bağlantı kesildi: {sebep}"), HataRengi, FontStyle.Italic);
        DurumMesaji($"Bağlantı kesildi: {sebep}");
        Text = "Chat İstemcisi - YMH219";
        KullanicilariGoster(Array.Empty<string>());
        KontrolleriGuncelle();
    }

    private void TxtKullanici_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnBaglan_Click(sender, EventArgs.Empty);
        }
    }

    private async void IstemciForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_istemci.Bagli || _kapatiliyor)
        {
            return;
        }

        // Sunucuya ayrıldığımızı bildirip öyle kapat
        e.Cancel = true;
        _kapatiliyor = true;
        await _istemci.BaglantiyiKesAsync();
        Close();
    }

    #endregion

    #region Mesajlaşma

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0 || !_istemci.Bagli)
        {
            return;
        }

        string? alici = cmbAlici.SelectedItem is string secilen && secilen != HerkesSecenegi ? secilen : null;

        try
        {
            await _istemci.MesajGonderAsync(metin, alici);
            txtMesaj.Clear();
        }
        catch (SohbetBaglantiException ex)
        {
            MessageBox.Show(this, ex.Message, "Gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        txtMesaj.Focus();
    }

    private void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // "ding" sesini engelle
            BtnGonder_Click(sender, EventArgs.Empty);
        }
    }

    private void LstKullanicilar_DoubleClick(object? sender, EventArgs e)
    {
        if (lstKullanicilar.SelectedItem is string kullanici && kullanici != _istemci.KullaniciAdi
            && cmbAlici.Items.Contains(kullanici))
        {
            cmbAlici.SelectedItem = kullanici;
            DurumMesaji($"Mesajlarınız artık sadece {kullanici} kullanıcısına gidecek. Herkese yazmak için Alıcı: Herkes seçin.");
            txtMesaj.Focus();
        }
    }

    private void MesajiGoster(Mesaj mesaj)
    {
        string zaman = $"[{mesaj.Zaman:HH:mm:ss}] ";

        switch (mesaj.Tur)
        {
            case MesajTuru.Sohbet:
            {
                bool benim = mesaj.Gonderen == _istemci.KullaniciAdi;
                SatirEkle(zaman, Color.DarkGray, FontStyle.Regular, yeniSatir: false);
                SatirEkle($"{mesaj.Gonderen}: ", benim ? BenimRengim : DigerRengi, FontStyle.Bold, yeniSatir: false);
                SatirEkle(mesaj.Icerik, DigerRengi, FontStyle.Regular);
                break;
            }

            case MesajTuru.Ozel:
            {
                string yon = mesaj.Gonderen == _istemci.KullaniciAdi
                    ? $"(Özel → {mesaj.Alici}) "
                    : $"(Özel) {mesaj.Gonderen}: ";
                SatirEkle(zaman, Color.DarkGray, FontStyle.Regular, yeniSatir: false);
                SatirEkle(yon, OzelRengi, FontStyle.Bold, yeniSatir: false);
                SatirEkle(mesaj.Icerik, OzelRengi, FontStyle.Italic);
                break;
            }

            default:
                SatirEkle($"{zaman}*** {mesaj.Icerik}", SistemRengi, FontStyle.Italic);
                break;
        }

        _gecmis.Add(mesaj.ToString());
    }

    private void KullanicilariGoster(IReadOnlyList<string> kullanicilar)
    {
        lstKullanicilar.BeginUpdate();
        lstKullanicilar.Items.Clear();
        foreach (string k in kullanicilar)
        {
            lstKullanicilar.Items.Add(k);
        }

        lstKullanicilar.EndUpdate();
        grpKullanicilar.Text = $"Çevrimiçi ({kullanicilar.Count})";

        // Alıcı listesi: Herkes + kendimiz dışındaki kullanıcılar (seçim korunur)
        string? onceki = cmbAlici.SelectedItem as string;
        cmbAlici.BeginUpdate();
        cmbAlici.Items.Clear();
        cmbAlici.Items.Add(HerkesSecenegi);
        foreach (string k in kullanicilar.Where(k => k != _istemci.KullaniciAdi))
        {
            cmbAlici.Items.Add(k);
        }

        cmbAlici.EndUpdate();
        cmbAlici.SelectedItem = onceki is not null && cmbAlici.Items.Contains(onceki) ? onceki : HerkesSecenegi;
    }

    #endregion

    #region Yardımcılar

    private void BtnGecmis_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek sohbet geçmişi yok.", "Geçmişi Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini Kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var yazici = new StreamWriter(dialog.FileName, append: false, Encoding.UTF8);
            yazici.WriteLine($"Sohbet geçmişi - {DateTime.Now:dd.MM.yyyy HH:mm}");
            yazici.WriteLine($"Kullanıcı: {_istemci.KullaniciAdi ?? txtKullanici.Text}");
            yazici.WriteLine(new string('-', 60));
            foreach (string satir in _gecmis)
            {
                yazici.WriteLine(satir);
            }

            DurumMesaji($"Sohbet geçmişi kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Dosya yazılamadı:\n{ex.Message}", "Kayıt Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string SistemSatiri(string metin)
    {
        string satir = $"[{DateTime.Now:HH:mm:ss}] *** {metin}";
        _gecmis.Add(satir);
        return satir;
    }

    /// <summary>RichTextBox'a renkli ve biçimli metin ekler.</summary>
    private void SatirEkle(string metin, Color renk, FontStyle stil, bool yeniSatir = true)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionColor = renk;
        using (var font = new Font(rtbSohbet.Font, stil))
        {
            rtbSohbet.SelectionFont = font;
        }

        rtbSohbet.AppendText(yeniSatir ? metin + Environment.NewLine : metin);
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    private void KontrolleriGuncelle()
    {
        bool bagli = _istemci.Bagli;
        bool baglantiAyarlariAcik = !bagli && !_baglaniyor;

        txtSunucu.Enabled = baglantiAyarlariAcik;
        nudPort.Enabled = baglantiAyarlariAcik;
        txtKullanici.Enabled = baglantiAyarlariAcik;
        btnBaglan.Enabled = baglantiAyarlariAcik;
        btnKes.Enabled = bagli;
        txtMesaj.Enabled = bagli;
        btnGonder.Enabled = bagli;
        cmbAlici.Enabled = bagli;

        (string metin, Color renk) = bagli
            ? ("●  Bağlı", Color.SeaGreen)
            : _baglaniyor
                ? ("●  Bağlanıyor...", Color.DarkOrange)
                : ("●  Bağlı değil", Color.DimGray);
        lblBaglanti.Text = metin;
        lblBaglanti.BackColor = renk;
    }

    private void DurumMesaji(string metin) => lblDurum.Text = metin;

    #endregion
}
