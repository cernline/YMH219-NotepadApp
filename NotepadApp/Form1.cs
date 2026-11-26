
namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly List<Not> notlar = new List<Not>();

        public Form1()
        {
            InitializeComponent();
            ListeyiYenile();
        }

        // ---- Listeleme ----

        // Liste her değişiklikte yeniden dolduruluyor, istenen not tekrar seçili hale getiriliyor.
        private void ListeyiYenile(Not? secilecek = null)
        {
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in notlar)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            if (secilecek != null && lstNotlar.Items.Contains(secilecek))
            {
                lstNotlar.SelectedItem = secilecek;
            }

            lblSayi.Text = "Toplam: " + notlar.Count + " not";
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
            notlar.Add(yeni);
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

            notlar.Remove(secili);
            lblDurum.Text = "Durum: Not silindi";
            AlanlariTemizle();
            ListeyiYenile();
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
