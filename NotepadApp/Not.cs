namespace NotepadApp
{
    // Bir notun başlığını, içeriğini, oluşturma ve düzenleme tarihini tutan sınıf.
    public class Not
    {
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // JSON dosyasından okunurken nesne bu kurucuyla oluşturuluyor, özellikler sonra dolduruluyor.
        public Not()
        {
        }

        public Not(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        // Başlık ya da içerik değiştiğinde düzenleme tarihi de güncelleniyor.
        public void Guncelle(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox notu başlığıyla göstersin diye.
        public override string ToString()
        {
            return Baslik;
        }
    }
}
