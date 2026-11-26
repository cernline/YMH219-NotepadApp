using System.Text;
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

        // Dosya yoksa FileNotFoundException, içerik bozuksa JsonException fırlatılıyor.
        // Okuma başarılı olmadan mevcut liste değiştirilmiyor.
        public void Yukle()
        {
            if (!File.Exists(DosyaYolu))
            {
                throw new FileNotFoundException("Not dosyası bulunamadı.", DosyaYolu);
            }

            string json = File.ReadAllText(DosyaYolu);
            List<Not>? okunan = JsonSerializer.Deserialize<List<Not>>(json);
            if (okunan == null)
            {
                throw new JsonException("Not dosyasında not listesi bulunamadı.");
            }

            // Başlığı ya da içeriği eksik kayıtlar listeye alınmıyor.
            okunan.RemoveAll(n => n == null || string.IsNullOrEmpty(n.Baslik) || n.Icerik == null);
            Notlar = okunan;
        }

        // Bozuk dosyanın üzerine yeni kayıt yazılıp eski notlar kaybolmasın diye dosya ayrı bir adla saklanıyor.
        public string BozukDosyayiYedekle()
        {
            string yedek = Path.ChangeExtension(DosyaYolu, ".bozuk.json");
            File.Copy(DosyaYolu, yedek, true);
            return yedek;
        }

        // Not, başlığı ve tarihleriyle birlikte düz metin dosyasına yazılıyor.
        public static void TxtOlarakKaydet(Not not, string yol)
        {
            using StreamWriter yazici = new StreamWriter(yol, false, Encoding.UTF8);
            yazici.WriteLine(not.Baslik);
            yazici.WriteLine("Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
            yazici.WriteLine("Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
            yazici.WriteLine();
            yazici.Write(not.Icerik);
        }
    }
}
