# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması.
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında dosya işlemleri (File I/O) ve
serileştirme (JSON) konularını uygulamak için geliştirilmiştir.

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms
- System.Text.Json (JSON serileştirme, .NET ile birlikte gelir; ek NuGet paketi yok)
- System.IO (StreamReader / StreamWriter)

## Kurulum ve çalıştırma

1. Depoyu klonlayın:
   `git clone https://github.com/cenaismail/YMH219-NotepadApp.git`
2. `NotepadApp.slnx` dosyasını Visual Studio 2022 veya üstü ile açın
   (".NET masaüstü geliştirme" iş yükü yüklü olmalıdır).
3. **F5** ile derleyip çalıştırın.

Notlar şu dosyada saklanır:
`%AppData%\YMH219-NotepadApp\notlar.json`

## Özellikler

- Not ekleme, listeleme, düzenleme ve silme (silmeden önce onay sorulur)
- Notlar JSON dosyasına kaydedilir, uygulama açılınca otomatik yüklenir
- Her notun oluşturma ve son düzenleme tarihi tutulur
- Seçili notu `.txt` olarak dışa aktarma
- Başlık veya içeriğe göre arama
- Kategori desteği ve kategoriye göre filtreleme
- Zengin metin: kalın, italik, altı çizili, yazı rengi ve yazı tipi
- Kaydedilmemiş değişiklik uyarısı (not değiştirirken ve çıkarken)
- Klavye kısayolları: Ctrl+N (yeni), Ctrl+S (kaydet), Ctrl+D (sil), Ctrl+E (dışa aktar)

### Hata yönetimi

- Not dosyası yoksa uygulama boş listeyle açılır.
- JSON dosyası bozuksa uygulama çökmez; bozuk dosyanın yedeği alınır ve kullanıcı bilgilendirilir.
- Okuma/yazma izni yoksa veya disk hatası olursa kullanıcıya açıklayıcı mesaj gösterilir.

## Proje yapısı

| Dosya | Görevi |
|---|---|
| `Not.cs` | Tek bir notu temsil eden sınıf (başlık, içerik, kategori, tarihler) |
| `NotYoneticisi.cs` | `List<Not>` koleksiyonunu yönetir; ekleme, silme, arama, JSON kaydetme/yükleme, dışa aktarma |
| `Form1.cs` | Kullanıcı arayüzü olayları |
| `Form1.Designer.cs` | Form tasarımı |

## Ekran görüntüleri

**Ana ekran:** solda arama, kategori filtresi ve not listesi; sağda not düzenleme alanı.

![Ana ekran](ekran-goruntuleri/ana-ekran.png)

**Kategori seçimi:** varsayılan kategoriler ve kullanıcının eklediği "Spor" kategorisi.

![Kategori seçimi](ekran-goruntuleri/kategoriler.png)

## Bilinen sınırlamalar / geliştirme notları

- Notlar tek bir JSON dosyasında tutulur; çok sayıda notta performans düşebilir.
- Silinen not geri alınamaz (çöp kutusu yok).
- Biçimlendirme yalnızca araç çubuğu düğmeleriyle yapılır.
- İleride yapılabilecekler: koyu tema, not kartları şeklinde modern arayüz,
  otomatik kaydetme, notları sabitleme ve kategori renkleri.

## Geliştirici

- **Ad Soyad:** _Cena İsmail_
- **Öğrenci No:** _250541615_

## Geliştirme sürecine dair not

Bu projenin geliştirilmesinde yapay zekâ asistanı (Claude) kullanılmıştır.
Asistan; adım adım yönlendirme, kod örnekleri ve hata ayıklama konusunda yardımcı oldu.
Proje kurulumu, test, ekran görüntüleri ve GitHub süreci öğrenci tarafından yürütülmüştür;
kodun tamamı incelenmiş ve açıklanabilir durumdadır.
