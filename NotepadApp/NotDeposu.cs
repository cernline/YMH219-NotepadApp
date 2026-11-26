using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace NotepadApp
{
    // Notların listesini tutan, listeyi JSON dosyasına kaydeden ve dosyadan geri yükleyen sınıf.
    public class NotDeposu
    {
        public List<Not> Notlar { get; private set; } = new List<Not>();
        public string DosyaYolu { get; }

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        public void Ekle(Not not)
        {
            Notlar.Add(not);
        }

        public void Sil(Not not)
        {
            Notlar.Remove(not);
        }

        public void Kaydet()
        {
            // Türkçe karakterler dosyada ç gibi kodlara çevrilmesin, dosya okunabilir kalsın diye.
            JsonSerializerOptions ayarlar = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };
            string json = JsonSerializer.Serialize(Notlar, ayarlar);
            File.WriteAllText(DosyaYolu, json);
        }
    }
}
