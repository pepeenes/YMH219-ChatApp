namespace ChatIstemci.Formlar;

partial class IstemciForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlBaglanti = new Panel();
        lblBaglanti = new Label();
        btnKes = new Button();
        btnBaglan = new Button();
        txtKullanici = new TextBox();
        lblKullanici = new Label();
        nudPort = new NumericUpDown();
        lblPort = new Label();
        txtSunucu = new TextBox();
        lblSunucu = new Label();
        splitContainer = new SplitContainer();
        grpSohbet = new GroupBox();
        rtbSohbet = new RichTextBox();
        grpKullanicilar = new GroupBox();
        lstKullanicilar = new ListBox();
        lblIpucu = new Label();
        pnlMesaj = new Panel();
        btnGecmis = new Button();
        btnGonder = new Button();
        txtMesaj = new TextBox();
        cmbAlici = new ComboBox();
        lblAlici = new Label();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        pnlBaglanti.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        grpSohbet.SuspendLayout();
        grpKullanicilar.SuspendLayout();
        pnlMesaj.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlBaglanti
        //
        pnlBaglanti.BackColor = Color.FromArgb(245, 247, 250);
        pnlBaglanti.Controls.Add(lblBaglanti);
        pnlBaglanti.Controls.Add(btnKes);
        pnlBaglanti.Controls.Add(btnBaglan);
        pnlBaglanti.Controls.Add(txtKullanici);
        pnlBaglanti.Controls.Add(lblKullanici);
        pnlBaglanti.Controls.Add(nudPort);
        pnlBaglanti.Controls.Add(lblPort);
        pnlBaglanti.Controls.Add(txtSunucu);
        pnlBaglanti.Controls.Add(lblSunucu);
        pnlBaglanti.Dock = DockStyle.Top;
        pnlBaglanti.Location = new Point(0, 0);
        pnlBaglanti.Name = "pnlBaglanti";
        pnlBaglanti.Size = new Size(900, 56);
        pnlBaglanti.TabIndex = 0;
        //
        // lblBaglanti
        //
        lblBaglanti.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblBaglanti.BackColor = Color.DimGray;
        lblBaglanti.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblBaglanti.ForeColor = Color.White;
        lblBaglanti.Location = new Point(764, 12);
        lblBaglanti.Name = "lblBaglanti";
        lblBaglanti.Size = new Size(124, 32);
        lblBaglanti.TabIndex = 8;
        lblBaglanti.Text = "●  Bağlı değil";
        lblBaglanti.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnKes
        //
        btnKes.Enabled = false;
        btnKes.Location = new Point(638, 12);
        btnKes.Name = "btnKes";
        btnKes.Size = new Size(118, 32);
        btnKes.TabIndex = 7;
        btnKes.Text = "Bağlantıyı Kes";
        btnKes.UseVisualStyleBackColor = true;
        btnKes.Click += BtnKes_Click;
        //
        // btnBaglan
        //
        btnBaglan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBaglan.Location = new Point(546, 12);
        btnBaglan.Name = "btnBaglan";
        btnBaglan.Size = new Size(86, 32);
        btnBaglan.TabIndex = 6;
        btnBaglan.Text = "Bağlan";
        btnBaglan.UseVisualStyleBackColor = true;
        btnBaglan.Click += BtnBaglan_Click;
        //
        // txtKullanici
        //
        txtKullanici.Location = new Point(404, 16);
        txtKullanici.MaxLength = 20;
        txtKullanici.Name = "txtKullanici";
        txtKullanici.PlaceholderText = "ör. Enes";
        txtKullanici.Size = new Size(130, 23);
        txtKullanici.TabIndex = 5;
        txtKullanici.KeyDown += TxtKullanici_KeyDown;
        //
        // lblKullanici
        //
        lblKullanici.AutoSize = true;
        lblKullanici.Location = new Point(316, 20);
        lblKullanici.Name = "lblKullanici";
        lblKullanici.Size = new Size(82, 15);
        lblKullanici.TabIndex = 4;
        lblKullanici.Text = "Kullanıcı adı:";
        //
        // nudPort
        //
        nudPort.Location = new Point(236, 16);
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(68, 23);
        nudPort.TabIndex = 3;
        nudPort.Value = new decimal(new int[] { 5555, 0, 0, 0 });
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(198, 20);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port:";
        //
        // txtSunucu
        //
        txtSunucu.Location = new Point(66, 16);
        txtSunucu.Name = "txtSunucu";
        txtSunucu.Size = new Size(120, 23);
        txtSunucu.TabIndex = 1;
        txtSunucu.Text = "127.0.0.1";
        //
        // lblSunucu
        //
        lblSunucu.AutoSize = true;
        lblSunucu.Location = new Point(12, 20);
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Size = new Size(48, 15);
        lblSunucu.TabIndex = 0;
        lblSunucu.Text = "Sunucu:";
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.FixedPanel = FixedPanel.Panel2;
        splitContainer.Location = new Point(0, 56);
        splitContainer.Name = "splitContainer";
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(grpSohbet);
        splitContainer.Panel1.Padding = new Padding(8, 6, 0, 0);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(grpKullanicilar);
        splitContainer.Panel2.Padding = new Padding(0, 6, 8, 0);
        splitContainer.Panel2MinSize = 160;
        splitContainer.Size = new Size(900, 470);
        splitContainer.SplitterDistance = 680;
        splitContainer.TabIndex = 1;
        //
        // grpSohbet
        //
        grpSohbet.Controls.Add(rtbSohbet);
        grpSohbet.Dock = DockStyle.Fill;
        grpSohbet.Location = new Point(8, 6);
        grpSohbet.Name = "grpSohbet";
        grpSohbet.Padding = new Padding(8, 4, 8, 8);
        grpSohbet.Size = new Size(672, 464);
        grpSohbet.TabIndex = 0;
        grpSohbet.TabStop = false;
        grpSohbet.Text = "Sohbet";
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.Location = new Point(8, 20);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.Size = new Size(656, 436);
        rtbSohbet.TabIndex = 0;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // grpKullanicilar
        //
        grpKullanicilar.Controls.Add(lstKullanicilar);
        grpKullanicilar.Controls.Add(lblIpucu);
        grpKullanicilar.Dock = DockStyle.Fill;
        grpKullanicilar.Location = new Point(0, 6);
        grpKullanicilar.Name = "grpKullanicilar";
        grpKullanicilar.Padding = new Padding(8, 4, 8, 8);
        grpKullanicilar.Size = new Size(208, 464);
        grpKullanicilar.TabIndex = 0;
        grpKullanicilar.TabStop = false;
        grpKullanicilar.Text = "Çevrimiçi (0)";
        //
        // lstKullanicilar
        //
        lstKullanicilar.BorderStyle = BorderStyle.None;
        lstKullanicilar.Dock = DockStyle.Fill;
        lstKullanicilar.Font = new Font("Segoe UI", 10F);
        lstKullanicilar.FormattingEnabled = true;
        lstKullanicilar.IntegralHeight = false;
        lstKullanicilar.Location = new Point(8, 20);
        lstKullanicilar.Name = "lstKullanicilar";
        lstKullanicilar.Size = new Size(192, 400);
        lstKullanicilar.TabIndex = 0;
        lstKullanicilar.TabStop = false;
        lstKullanicilar.DoubleClick += LstKullanicilar_DoubleClick;
        //
        // lblIpucu
        //
        lblIpucu.Dock = DockStyle.Bottom;
        lblIpucu.ForeColor = SystemColors.GrayText;
        lblIpucu.Location = new Point(8, 420);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Size = new Size(192, 36);
        lblIpucu.TabIndex = 1;
        lblIpucu.Text = "Özel mesaj için kullanıcıya çift tıklayın.";
        lblIpucu.TextAlign = ContentAlignment.BottomLeft;
        //
        // pnlMesaj
        //
        pnlMesaj.Controls.Add(btnGecmis);
        pnlMesaj.Controls.Add(btnGonder);
        pnlMesaj.Controls.Add(txtMesaj);
        pnlMesaj.Controls.Add(cmbAlici);
        pnlMesaj.Controls.Add(lblAlici);
        pnlMesaj.Dock = DockStyle.Bottom;
        pnlMesaj.Location = new Point(0, 526);
        pnlMesaj.Name = "pnlMesaj";
        pnlMesaj.Size = new Size(900, 52);
        pnlMesaj.TabIndex = 2;
        //
        // btnGecmis
        //
        btnGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGecmis.Location = new Point(768, 11);
        btnGecmis.Name = "btnGecmis";
        btnGecmis.Size = new Size(120, 30);
        btnGecmis.TabIndex = 4;
        btnGecmis.Text = "Geçmişi Kaydet...";
        btnGecmis.UseVisualStyleBackColor = true;
        btnGecmis.Click += BtnGecmis_Click;
        //
        // btnGonder
        //
        btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGonder.Enabled = false;
        btnGonder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGonder.Location = new Point(676, 11);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(86, 30);
        btnGonder.TabIndex = 3;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += BtnGonder_Click;
        //
        // txtMesaj
        //
        txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMesaj.Enabled = false;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Location = new Point(196, 12);
        txtMesaj.MaxLength = 1000;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
        txtMesaj.Size = new Size(472, 26);
        txtMesaj.TabIndex = 2;
        txtMesaj.KeyDown += TxtMesaj_KeyDown;
        //
        // cmbAlici
        //
        cmbAlici.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAlici.Enabled = false;
        cmbAlici.FormattingEnabled = true;
        cmbAlici.Location = new Point(54, 14);
        cmbAlici.Name = "cmbAlici";
        cmbAlici.Size = new Size(132, 23);
        cmbAlici.TabIndex = 1;
        //
        // lblAlici
        //
        lblAlici.AutoSize = true;
        lblAlici.Location = new Point(12, 18);
        lblAlici.Name = "lblAlici";
        lblAlici.Size = new Size(36, 15);
        lblAlici.TabIndex = 0;
        lblAlici.Text = "Alıcı:";
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Location = new Point(0, 578);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 22);
        statusStrip.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(885, 17);
        lblDurum.Spring = true;
        lblDurum.Text = "Sunucu adresini ve kullanıcı adını girip Bağlan'a basın.";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // IstemciForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(splitContainer);
        Controls.Add(pnlMesaj);
        Controls.Add(pnlBaglanti);
        Controls.Add(statusStrip);
        MinimumSize = new Size(760, 420);
        Name = "IstemciForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Chat İstemcisi - YMH219";
        FormClosing += IstemciForm_FormClosing;
        pnlBaglanti.ResumeLayout(false);
        pnlBaglanti.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        grpSohbet.ResumeLayout(false);
        grpKullanicilar.ResumeLayout(false);
        pnlMesaj.ResumeLayout(false);
        pnlMesaj.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlBaglanti;
    private Label lblSunucu;
    private TextBox txtSunucu;
    private Label lblPort;
    private NumericUpDown nudPort;
    private Label lblKullanici;
    private TextBox txtKullanici;
    private Button btnBaglan;
    private Button btnKes;
    private Label lblBaglanti;
    private SplitContainer splitContainer;
    private GroupBox grpSohbet;
    private RichTextBox rtbSohbet;
    private GroupBox grpKullanicilar;
    private ListBox lstKullanicilar;
    private Label lblIpucu;
    private Panel pnlMesaj;
    private Label lblAlici;
    private ComboBox cmbAlici;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnGecmis;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
}
