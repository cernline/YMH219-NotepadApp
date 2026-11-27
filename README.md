# YMH219-NotepadApp

Windows Forms ile yapılmış, notları bilgisayarda kalıcı olarak saklayan bir not defteri uygulaması. Başlık ve içerikten oluşan notlar eklenebiliyor, listelenebiliyor, düzenlenebiliyor ve silinebiliyor. Notlar JSON biçiminde bir dosyaya kaydediliyor ve uygulama açıldığında otomatik olarak geri yükleniyor; seçilen bir not düz metin (.txt) olarak dışa aktarılabiliyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- System.Text.Json: notların JSON dosyasına kaydedilmesi ve geri okunması (.NET ile birlikte geliyor, ayrıca NuGet paketi gerekmiyor)
- System.IO: File ve StreamWriter ile dosya işlemleri

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-NotepadApp.git
   ```
2. `NotepadApp.sln` dosyasını Visual Studio ile açın.
3. F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

### Kullanım

- Başlık ve içerik yazıp **Ekle** ile yeni not eklenir.
- Listeden seçilen not alanlara gelir; değiştirip **Güncelle** ile kaydedilir. **Yeni Not** alanları boşaltır.
- **Sil** seçilen notu onay sorduktan sonra siler.
- **Dosya > Kaydet** (Ctrl+S) notları dosyaya yazar, **Dosya > Yükle** dosyadaki notları yeniden okur.
- **Dosya > .txt Olarak Dışa Aktar** seçilen notu metin dosyasına kaydeder.
- **Ara** kutusuna yazılan metin başlıkta ve içerikte aranır.

Notlar programın çalıştığı klasördeki `notlar.json` dosyasında tutuluyor:

```json
[
  {
    "Baslik": "Alışveriş listesi",
    "Icerik": "Süt\r\nYumurta\r\nEkmek",
    "OlusturmaTarihi": "2026-11-26T20:41:12.5480329+03:00",
    "DuzenlemeTarihi": "2026-11-26T20:41:12.5480329+03:00"
  }
]
```

## Özellikler

- Not ekleme, listeleme, düzenleme ve silme; başlık boş bırakılırsa uyarı veriliyor, silmeden önce onay soruluyor
- Her notun oluşturma ve düzenleme tarihi tutuluyor, seçilen notun tarihleri formda gösteriliyor
- Notlar `List<Not>` koleksiyonunda tutuluyor ve JSON dosyasına serileştirilerek kaydediliyor
- Uygulama açılırken notlar dosyadan otomatik olarak yükleniyor
- Dosya bulunamazsa boş listeyle başlanıyor, Yükle seçildiğinde kullanıcıya bildiriliyor
- Dosya bozuksa kullanıcı uyarılıyor ve eski dosya `notlar.bozuk.json` adıyla saklanıyor, böylece yeni kayıt eski notların üzerine yazılmıyor
- Seçilen not başlığı ve tarihleriyle birlikte .txt dosyasına aktarılabiliyor
- Başlığa veya içeriğe göre arama (büyük/küçük harf fark etmiyor)
- Kaydedilmemiş değişiklik varsa durum etiketinde gösteriliyor, form kapanırken kaydedilip kaydedilmeyeceği soruluyor

Kullanılan sınıflar:

| Sınıf | Görevi |
|---|---|
| `Not` | Başlık, içerik, oluşturma ve düzenleme tarihini tutuyor; notu güncelleyip düzenleme tarihini yeniliyor, aramada metnin notta geçip geçmediğine bakıyor |
| `NotDeposu` | Notların listesini tutuyor; listeyi JSON dosyasına kaydediyor ve dosyadan yüklüyor, bir notu .txt olarak dışa aktarıyor |
| `Form1` | Listeleme, ekleme, düzenleme, silme, arama ve Dosya menüsü işlemlerini yönetiyor, hataları kullanıcıya gösteriyor |

## Ekran Görüntüleri

Notların listelenmesi ve seçilen notun düzenlenmesi:

![Ana ekran](screenshots/ana_ekran.png)

Başlıkta ve içerikte arama:

![Arama](screenshots/arama.png)

## Bilinen Sınırlamalar

- Notlar her işlemden sonra otomatik kaydedilmiyor; Dosya > Kaydet ile kaydediliyor. Kaydetmeden kapatılırsa uygulama soruyor.
- `notlar.json` programın çalıştığı klasörde tutulduğu için program başka bir klasöre taşınırsa notlar dosyasının da taşınması gerekiyor.
- Not içeriği düz metin; kalın, italik gibi biçimlendirme yok.
- Dışa aktarma her seferinde tek bir not için yapılıyor.
- Arama yapılırken eklenen ya da güncellenen not aranan metni içermiyorsa listede görünmüyor; arama kutusu temizlenince tüm notlar tekrar listeleniyor.

## Geliştirici

Ceren Çam – 250541073
