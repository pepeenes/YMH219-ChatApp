namespace ChatSunucu.Formlar;

partial class SunucuForm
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
        pnlUst = new Panel();
        lblDurum = new Label();
        btnDurdur = new Button();
        btnBaslat = new Button();
        chkYerelAg = new CheckBox();
        nudPort = new NumericUpDown();
        lblPort = new Label();
        splitContainer = new SplitContainer();
        grpIstemciler = new GroupBox();
        lvIstemciler = new ListView();
        colKullanici = new ColumnHeader();
        colAdres = new ColumnHeader();
        colBaglanma = new ColumnHeader();
        colMesaj = new ColumnHeader();
        grpGunluk = new GroupBox();
        rtbGunluk = new RichTextBox();
        pnlAlt = new Panel();
        btnGunlukKaydet = new Button();
        btnDuyuru = new Button();
        txtDuyuru = new TextBox();
        lblDuyuru = new Label();
        statusStrip = new StatusStrip();
        lblAdresler = new ToolStripStatusLabel();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        grpIstemciler.SuspendLayout();
        grpGunluk.SuspendLayout();
        pnlAlt.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BackColor = Color.FromArgb(245, 247, 250);
        pnlUst.Controls.Add(lblDurum);
        pnlUst.Controls.Add(btnDurdur);
        pnlUst.Controls.Add(btnBaslat);
        pnlUst.Controls.Add(chkYerelAg);
        pnlUst.Controls.Add(nudPort);
        pnlUst.Controls.Add(lblPort);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Location = new Point(0, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(900, 56);
        pnlUst.TabIndex = 0;
        //
        // lblDurum
        //
        lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDurum.BackColor = Color.DimGray;
        lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDurum.ForeColor = Color.White;
        lblDurum.Location = new Point(636, 12);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(252, 32);
        lblDurum.TabIndex = 5;
        lblDurum.Text = "■  Durduruldu";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnDurdur
        //
        btnDurdur.Enabled = false;
        btnDurdur.Location = new Point(516, 12);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(100, 32);
        btnDurdur.TabIndex = 4;
        btnDurdur.Text = "Durdur";
        btnDurdur.UseVisualStyleBackColor = true;
        btnDurdur.Click += BtnDurdur_Click;
        //
        // btnBaslat
        //
        btnBaslat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBaslat.Location = new Point(380, 12);
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new Size(130, 32);
        btnBaslat.TabIndex = 3;
        btnBaslat.Text = "Sunucuyu Başlat";
        btnBaslat.UseVisualStyleBackColor = true;
        btnBaslat.Click += BtnBaslat_Click;
        //
        // chkYerelAg
        //
        chkYerelAg.AutoSize = true;
        chkYerelAg.Checked = true;
        chkYerelAg.CheckState = CheckState.Checked;
        chkYerelAg.Location = new Point(146, 19);
        chkYerelAg.Name = "chkYerelAg";
        chkYerelAg.Size = new Size(215, 19);
        chkYerelAg.TabIndex = 2;
        chkYerelAg.Text = "Yerel ağdan bağlantılara izin ver";
        chkYerelAg.UseVisualStyleBackColor = true;
        //
        // nudPort
        //
        nudPort.Location = new Point(52, 16);
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(80, 23);
        nudPort.TabIndex = 1;
        nudPort.Value = new decimal(new int[] { 5555, 0, 0, 0 });
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(12, 20);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.TabIndex = 0;
        lblPort.Text = "Port:";
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 56);
        splitContainer.Name = "splitContainer";
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(grpIstemciler);
        splitContainer.Panel1.Padding = new Padding(8, 6, 0, 0);
        splitContainer.Panel1MinSize = 300;
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(grpGunluk);
        splitContainer.Panel2.Padding = new Padding(0, 6, 8, 0);
        splitContainer.Panel2MinSize = 300;
        splitContainer.Size = new Size(900, 474);
        splitContainer.SplitterDistance = 410;
        splitContainer.TabIndex = 1;
        //
        // grpIstemciler
        //
        grpIstemciler.Controls.Add(lvIstemciler);
        grpIstemciler.Dock = DockStyle.Fill;
        grpIstemciler.Location = new Point(8, 6);
        grpIstemciler.Name = "grpIstemciler";
        grpIstemciler.Padding = new Padding(8, 4, 8, 8);
        grpIstemciler.Size = new Size(402, 468);
        grpIstemciler.TabIndex = 0;
        grpIstemciler.TabStop = false;
        grpIstemciler.Text = "Bağlı İstemciler (0)";
        //
        // lvIstemciler
        //
        lvIstemciler.Columns.AddRange(new ColumnHeader[] { colKullanici, colAdres, colBaglanma, colMesaj });
        lvIstemciler.Dock = DockStyle.Fill;
        lvIstemciler.FullRowSelect = true;
        lvIstemciler.GridLines = true;
        lvIstemciler.Location = new Point(8, 20);
        lvIstemciler.MultiSelect = false;
        lvIstemciler.Name = "lvIstemciler";
        lvIstemciler.Size = new Size(386, 440);
        lvIstemciler.TabIndex = 0;
        lvIstemciler.UseCompatibleStateImageBehavior = false;
        lvIstemciler.View = View.Details;
        //
        // colKullanici
        //
        colKullanici.Text = "Kullanıcı";
        colKullanici.Width = 100;
        //
        // colAdres
        //
        colAdres.Text = "Adres (IP:Port)";
        colAdres.Width = 130;
        //
        // colBaglanma
        //
        colBaglanma.Text = "Bağlanma";
        colBaglanma.Width = 80;
        //
        // colMesaj
        //
        colMesaj.Text = "Mesaj";
        colMesaj.TextAlign = HorizontalAlignment.Right;
        colMesaj.Width = 60;
        //
        // grpGunluk
        //
        grpGunluk.Controls.Add(rtbGunluk);
        grpGunluk.Dock = DockStyle.Fill;
        grpGunluk.Location = new Point(0, 6);
        grpGunluk.Name = "grpGunluk";
        grpGunluk.Padding = new Padding(8, 4, 8, 8);
        grpGunluk.Size = new Size(478, 468);
        grpGunluk.TabIndex = 0;
        grpGunluk.TabStop = false;
        grpGunluk.Text = "Sunucu Günlüğü";
        //
        // rtbGunluk
        //
        rtbGunluk.BackColor = Color.White;
        rtbGunluk.BorderStyle = BorderStyle.None;
        rtbGunluk.Dock = DockStyle.Fill;
        rtbGunluk.Font = new Font("Consolas", 9.75F);
        rtbGunluk.Location = new Point(8, 20);
        rtbGunluk.Name = "rtbGunluk";
        rtbGunluk.ReadOnly = true;
        rtbGunluk.Size = new Size(462, 440);
        rtbGunluk.TabIndex = 0;
        rtbGunluk.Text = "";
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(btnGunlukKaydet);
        pnlAlt.Controls.Add(btnDuyuru);
        pnlAlt.Controls.Add(txtDuyuru);
        pnlAlt.Controls.Add(lblDuyuru);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 530);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(900, 48);
        pnlAlt.TabIndex = 2;
        //
        // btnGunlukKaydet
        //
        btnGunlukKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGunlukKaydet.Location = new Point(758, 9);
        btnGunlukKaydet.Name = "btnGunlukKaydet";
        btnGunlukKaydet.Size = new Size(130, 30);
        btnGunlukKaydet.TabIndex = 3;
        btnGunlukKaydet.Text = "Günlüğü Kaydet...";
        btnGunlukKaydet.UseVisualStyleBackColor = true;
        btnGunlukKaydet.Click += BtnGunlukKaydet_Click;
        //
        // btnDuyuru
        //
        btnDuyuru.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDuyuru.Enabled = false;
        btnDuyuru.Location = new Point(622, 9);
        btnDuyuru.Name = "btnDuyuru";
        btnDuyuru.Size = new Size(130, 30);
        btnDuyuru.TabIndex = 2;
        btnDuyuru.Text = "Herkese Duyur";
        btnDuyuru.UseVisualStyleBackColor = true;
        btnDuyuru.Click += BtnDuyuru_Click;
        //
        // txtDuyuru
        //
        txtDuyuru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDuyuru.Enabled = false;
        txtDuyuru.Location = new Point(70, 12);
        txtDuyuru.MaxLength = 500;
        txtDuyuru.Name = "txtDuyuru";
        txtDuyuru.PlaceholderText = "Tüm kullanıcılara gönderilecek duyuru...";
        txtDuyuru.Size = new Size(544, 23);
        txtDuyuru.TabIndex = 1;
        txtDuyuru.KeyDown += TxtDuyuru_KeyDown;
        //
        // lblDuyuru
        //
        lblDuyuru.AutoSize = true;
        lblDuyuru.Location = new Point(12, 16);
        lblDuyuru.Name = "lblDuyuru";
        lblDuyuru.Size = new Size(48, 15);
        lblDuyuru.TabIndex = 0;
        lblDuyuru.Text = "Duyuru:";
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblAdresler });
        statusStrip.Location = new Point(0, 578);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 22);
        statusStrip.TabIndex = 3;
        //
        // lblAdresler
        //
        lblAdresler.Name = "lblAdresler";
        lblAdresler.Size = new Size(885, 17);
        lblAdresler.Spring = true;
        lblAdresler.Text = "Sunucu çalışmıyor.";
        lblAdresler.TextAlign = ContentAlignment.MiddleLeft;
        //
        // SunucuForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(splitContainer);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Controls.Add(statusStrip);
        MinimumSize = new Size(760, 420);
        Name = "SunucuForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Chat Sunucusu - YMH219";
        FormClosing += SunucuForm_FormClosing;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        grpIstemciler.ResumeLayout(false);
        grpGunluk.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlUst;
    private Label lblPort;
    private NumericUpDown nudPort;
    private CheckBox chkYerelAg;
    private Button btnBaslat;
    private Button btnDurdur;
    private Label lblDurum;
    private SplitContainer splitContainer;
    private GroupBox grpIstemciler;
    private ListView lvIstemciler;
    private ColumnHeader colKullanici;
    private ColumnHeader colAdres;
    private ColumnHeader colBaglanma;
    private ColumnHeader colMesaj;
    private GroupBox grpGunluk;
    private RichTextBox rtbGunluk;
    private Panel pnlAlt;
    private Label lblDuyuru;
    private TextBox txtDuyuru;
    private Button btnDuyuru;
    private Button btnGunlukKaydet;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblAdresler;
}
