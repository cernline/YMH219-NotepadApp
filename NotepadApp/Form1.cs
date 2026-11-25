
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

        private void ListeyiYenile()
        {
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in notlar)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            lblSayi.Text = "Toplam: " + notlar.Count + " not";
        }

        // ---- Ekleme, düzenleme, silme ----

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
            txtBaslik.Clear();
            txtIcerik.Clear();
            ListeyiYenile();
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
