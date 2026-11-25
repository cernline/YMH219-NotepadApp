namespace NotepadApp
{
    // Bir notun başlığını, içeriğini, oluşturma ve düzenleme tarihini tutan sınıf.
    public class Not
    {
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        public Not(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        // ListBox notu başlığıyla göstersin diye.
        public override string ToString()
        {
            return Baslik;
        }
    }
}
