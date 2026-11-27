using System.Text.Json;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposu depo;
        private bool degisiklikVar;

        public Form1()
        {
            InitializeComponent();
            depo = new NotDeposu(Path.Combine(Application.StartupPath, "notlar.json"));
            NotlariYukle(false);
        }

        // ---- Listeleme ----

        // Liste her değişiklikte yeniden dolduruluyor, istenen not tekrar seçili hale getiriliyor.
        private void ListeyiYenile(Not? secilecek = null)
        {
            string aranan = txtAra.Text.Trim();
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in depo.Notlar)
            {
                // Arama kutusu doluysa yalnızca eşleşen notlar gösteriliyor.
                if (aranan == "" || not.Iceriyor(aranan))
                {
                    lstNotlar.Items.Add(not);
                }
            }
            lstNotlar.EndUpdate();

            if (secilecek != null && lstNotlar.Items.Contains(secilecek))
            {
                lstNotlar.SelectedItem = secilecek;
            }

            lblSayi.Text = aranan == ""
                ? "Toplam: " + depo.Notlar.Count + " not"
                : "Bulunan: " + lstNotlar.Items.Count + " / " + depo.Notlar.Count + " not";
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            ListeyiYenile(lstNotlar.SelectedItem as Not);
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
            DegisiklikOldu("Not eklendi");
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
            DegisiklikOldu("Not güncellendi");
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
            DegisiklikOldu("Not silindi");
            AlanlariTemizle();
            ListeyiYenile();
        }

        // Kaydedilmemiş değişiklik olduğu durum etiketinde gösteriliyor.
        private void DegisiklikOldu(string mesaj)
        {
            degisiklikVar = true;
            lblDurum.Text = "Durum: " + mesaj + " (kaydedilmedi)";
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

            degisiklikVar = false;
            lblDurum.Text = "Durum: Notlar kaydedildi";
            return true;
        }

        private void mnuYukle_Click(object sender, EventArgs e)
        {
            if (degisiklikVar)
            {
                DialogResult cevap = MessageBox.Show("Kaydedilmemiş değişiklikler kaybolacak. Notlar dosyadan yeniden yüklensin mi?",
                    "Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
            }
            NotlariYukle(true);
        }

        // Uygulama açılırken de çağrılıyor; dosya henüz yoksa açılışta uyarı gösterilmiyor.
        private void NotlariYukle(bool dosyaYoksaUyar)
        {
            try
            {
                depo.Yukle();
                lblDurum.Text = "Durum: Notlar yüklendi";
            }
            catch (FileNotFoundException)
            {
                if (dosyaYoksaUyar)
                {
                    MessageBox.Show("Kayıtlı not dosyası bulunamadı:\n" + depo.DosyaYolu, "Yükleme Hatası");
                }
                lblDurum.Text = "Durum: Kayıtlı not yok";
            }
            catch (JsonException)
            {
                string yedek = depo.BozukDosyayiYedekle();
                MessageBox.Show("Not dosyası bozuk olduğu için okunamadı. Eski dosya " + Path.GetFileName(yedek)
                    + " adıyla saklandı.", "Yükleme Hatası");
                lblDurum.Text = "Durum: Not dosyası okunamadı";
            }
            catch (IOException ex)
            {
                MessageBox.Show("Not dosyası okunamadı: " + ex.Message, "Yükleme Hatası");
                lblDurum.Text = "Durum: Not dosyası okunamadı";
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Not dosyasını okuma izni yok: " + ex.Message, "Yükleme Hatası");
                lblDurum.Text = "Durum: Not dosyası okunamadı";
            }

            degisiklikVar = false;
            AlanlariTemizle();
            ListeyiYenile();
        }

        private void mnuDisaAktar_Click(object sender, EventArgs e)
        {
            Not? secili = lstNotlar.SelectedItem as Not;
            if (secili == null)
            {
                MessageBox.Show("Dışa aktarmak için listeden bir not seçin.", "Uyarı");
                return;
            }

            using SaveFileDialog dosyaKaydet = new SaveFileDialog();
            dosyaKaydet.Filter = "Metin dosyası|*.txt";
            dosyaKaydet.FileName = DosyaAdinaCevir(secili.Baslik);
            if (dosyaKaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                NotDeposu.TxtOlarakKaydet(secili, dosyaKaydet.FileName);
                lblDurum.Text = "Durum: Not " + Path.GetFileName(dosyaKaydet.FileName) + " dosyasına aktarıldı";
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Dışa Aktarma Hatası");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Seçilen konuma yazma izni yok: " + ex.Message, "Dışa Aktarma Hatası");
            }
        }

        // Başlıkta dosya adında kullanılamayan karakterler varsa alt çizgiyle değiştiriliyor.
        private static string DosyaAdinaCevir(string baslik)
        {
            foreach (char karakter in Path.GetInvalidFileNameChars())
            {
                baslik = baslik.Replace(karakter, '_');
            }
            return baslik + ".txt";
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Kaydedilmemiş değişiklik varsa kapatmadan önce kullanıcıya soruluyor.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!degisiklikVar)
            {
                return;
            }

            DialogResult cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kapatmadan önce kaydedilsin mi?",
                "Not Defteri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (cevap == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            else if (cevap == DialogResult.Yes && !NotlariKaydet())
            {
                e.Cancel = true;
            }
        }
    }
}
