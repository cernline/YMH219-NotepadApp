namespace NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuDosya = new ToolStripMenuItem();
            mnuKaydet = new ToolStripMenuItem();
            mnuYukle = new ToolStripMenuItem();
            mnuDisaAktar = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuCikis = new ToolStripMenuItem();
            lblAra = new Label();
            txtAra = new TextBox();
            lstNotlar = new ListBox();
            lblSayi = new Label();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            txtIcerik = new TextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            lblDurum = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDosya });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(860, 28);
            menuStrip1.TabIndex = 0;
            //
            // mnuDosya
            //
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuKaydet, mnuYukle, mnuDisaAktar, toolStripSeparator1, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Size = new Size(57, 24);
            mnuDosya.Text = "Dosya";
            //
            // mnuKaydet
            //
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            mnuKaydet.Size = new Size(250, 26);
            mnuKaydet.Text = "Kaydet";
            mnuKaydet.Click += mnuKaydet_Click;
            //
            // mnuYukle
            //
            mnuYukle.Name = "mnuYukle";
            mnuYukle.Size = new Size(250, 26);
            mnuYukle.Text = "Yükle";
            mnuYukle.Click += mnuYukle_Click;
            //
            // mnuDisaAktar
            //
            mnuDisaAktar.Name = "mnuDisaAktar";
            mnuDisaAktar.Size = new Size(250, 26);
            mnuDisaAktar.Text = ".txt Olarak Dışa Aktar";
            mnuDisaAktar.Click += mnuDisaAktar_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(247, 6);
            //
            // mnuCikis
            //
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Size = new Size(250, 26);
            mnuCikis.Text = "Çıkış";
            mnuCikis.Click += mnuCikis_Click;
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(12, 40);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(34, 20);
            lblAra.TabIndex = 1;
            lblAra.Text = "Ara:";
            //
            // txtAra
            //
            txtAra.Location = new Point(52, 37);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(230, 27);
            txtAra.TabIndex = 2;
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // lstNotlar
            //
            lstNotlar.FormattingEnabled = true;
            lstNotlar.IntegralHeight = false;
            lstNotlar.Location = new Point(12, 70);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(270, 410);
            lstNotlar.TabIndex = 3;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            //
            // lblSayi
            //
            lblSayi.AutoSize = true;
            lblSayi.Location = new Point(12, 486);
            lblSayi.Name = "lblSayi";
            lblSayi.Size = new Size(97, 20);
            lblSayi.TabIndex = 4;
            lblSayi.Text = "Toplam: 0 not";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(300, 40);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(50, 20);
            lblBaslik.TabIndex = 5;
            lblBaslik.Text = "Başlık:";
            //
            // txtBaslik
            //
            txtBaslik.Location = new Point(300, 64);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(548, 27);
            txtBaslik.TabIndex = 6;
            //
            // lblIcerik
            //
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(300, 100);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(52, 20);
            lblIcerik.TabIndex = 7;
            lblIcerik.Text = "İçerik:";
            //
            // txtIcerik
            //
            txtIcerik.AcceptsReturn = true;
            txtIcerik.Location = new Point(300, 124);
            txtIcerik.Multiline = true;
            txtIcerik.Name = "txtIcerik";
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.Size = new Size(548, 316);
            txtIcerik.TabIndex = 8;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.ForeColor = SystemColors.GrayText;
            lblTarih.Location = new Point(300, 448);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(0, 20);
            lblTarih.TabIndex = 9;
            //
            // btnYeni
            //
            btnYeni.Location = new Point(300, 478);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(100, 34);
            btnYeni.TabIndex = 10;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            //
            // btnEkle
            //
            btnEkle.Location = new Point(408, 478);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 34);
            btnEkle.TabIndex = 11;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            //
            // btnGuncelle
            //
            btnGuncelle.Location = new Point(516, 478);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(100, 34);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            //
            // btnSil
            //
            btnSil.Location = new Point(624, 478);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 13;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 524);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(97, 20);
            lblDurum.TabIndex = 14;
            lblDurum.Text = "Durum: Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 556);
            Controls.Add(lblDurum);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(txtIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lblSayi);
            Controls.Add(lstNotlar);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            FormClosing += Form1_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuKaydet;
        private ToolStripMenuItem mnuYukle;
        private ToolStripMenuItem mnuDisaAktar;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuCikis;
        private Label lblAra;
        private TextBox txtAra;
        private ListBox lstNotlar;
        private Label lblSayi;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private TextBox txtIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Label lblDurum;
    }
}
