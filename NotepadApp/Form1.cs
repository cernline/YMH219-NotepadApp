
namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposu depo;

        public Form1()
        {
            InitializeComponent();
            depo = new NotDeposu(Path.Combine(Application.StartupPath, "notlar.json"));
            ListeyiYenile();
        }

        // ---- Listeleme ----

        // Liste her değişiklikte yeniden dolduruluyor, istenen not tekrar seçili hale getiriliyor.
        private void ListeyiYenile(Not? secilecek = null)
        {
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in depo.Notlar)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            if (secilecek != null && lstNotlar.Items.Contains(secilecek))
            {
                lstNotlar.SelectedItem = secilecek;
            }

            lblSayi.Text = "Toplam: " + depo.Notlar.Count + " not";
        }

        // Listeden seçilen not başlık ve içerik alanlarına getiriliyor.
        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Not? secili = lstNotlar.SelectedItem as Not;
            if (secili == null)
            {
                return;
            }

            txtBaslik.Text = secili.Baslik;
            txtIcerik.Text = secili.Icerik;
            lblTarih.Text = "Oluşturma: " + secili.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm")
                + "     Düzenleme: " + secili.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        }

        // ---- Ekleme, düzenleme, silme ----

        private void btnYeni_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
            txtBaslik.Focus();
        }

        // Seçim kaldırılıp alanlar boşaltılıyor, böylece yeni bir not yazılabiliyor.
        private void AlanlariTemizle()
        {
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            txtIcerik.Clear();
            lblTarih.Text = "";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Not eklemek için bir başlık yazın.", "Uyarı");
                return;
            }

            Not yeni = new Not(baslik, txtIcerik.Text);
            depo.Ekle(yeni);
            lblDurum.Text = "Durum: Not eklendi";
            ListeyiYenile(yeni);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Not? secili = lstNotlar.SelectedItem as Not;
            if (secili == null)
            {
                MessageBox.Show("Güncellemek için listeden bir not seçin.", "Uyarı");
                return;
            }

            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Başlık boş bırakılamaz.", "Uyarı");
                return;
            }

            secili.Guncelle(baslik, txtIcerik.Text);
            lblDurum.Text = "Durum: Not güncellendi";
            ListeyiYenile(secili);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Not? secili = lstNotlar.SelectedItem as Not;
            if (secili == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Uyarı");
                return;
            }

            DialogResult cevap = MessageBox.Show("\"" + secili.Baslik + "\" notu silinsin mi?", "Notu Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            depo.Sil(secili);
            lblDurum.Text = "Durum: Not silindi";
            AlanlariTemizle();
            ListeyiYenile();
        }

        // ---- Dosya işlemleri ----

        private void mnuKaydet_Click(object sender, EventArgs e)
        {
            NotlariKaydet();
        }

        // Kaydetme başarısız olursa false dönüyor.
        private bool NotlariKaydet()
        {
            try
            {
                depo.Kaydet();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Notlar kaydedilemedi: " + ex.Message, "Kaydetme Hatası");
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Notlar kaydedilemedi, dosyaya yazma izni yok: " + ex.Message, "Kaydetme Hatası");
                return false;
            }

            lblDurum.Text = "Durum: Notlar kaydedildi";
            return true;
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
