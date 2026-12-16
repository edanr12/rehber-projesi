# RehberApp

Kurum içi kişi kayıtlarının tutulduğu, düzenlendiği ve raporlandığı web tabanlı rehber uygulaması.

## Özellikler

- Kişi ekleme, düzenleme ve silme (ad, soyad, e-posta, telefon, ünvan, birim, isteğe bağlı açıklama)
- Birim ve ünvanlar metin olarak girilmez, uygulama üzerinden tanımlanıp listeden seçilir
- Genel arama ve birime göre filtreleme
- Rehberi CSV olarak indirme (arama ve filtreye göre)
- Telefon (11 hane, sadece rakam) ve e-posta doğrulama
- Aynı e-posta veya telefonla mükerrer kayıt uyarısı
- Son eklenen kişi listenin en üstünde görünür
- Yönetici için rapor sayfası (birim ve ünvan dağılımı, son eklenenler)

## Kullanıcı Rolleri

| İşlem | Yönetici | Kullanıcı |
|---|---|---|
| Kişi ekleme ve silme | ✔ | ✘ |
| Kişi bilgilerini düzenleme | ✔ | ✘ |
| Açıklama alanına yazma | ✔ | ✔ |
| Arama, filtreleme, CSV indirme | ✔ | ✔ |
| Birim ve ünvan yönetimi | ✔ | ✘ |
| Rapor sayfası | ✔ | ✘ |

Kayıt ve giriş e-posta ile yapılır. Kayıt olabilmek için e-postanın rehberde kayıtlı olması gerekir. Yönetici hesabı, kayıt sırasında yönetici kodu girilerek açılır (kod `appsettings.json` içindeki `YoneticiKodu` alanında tutulur). Şifreler PBKDF2 ile hash'lenerek saklanır. Şifre unutulursa güvenlik sorusuyla yenilenir.

## Kullanılan Teknolojiler

- C# ve ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQLite
- Bootstrap 5
- Cookie tabanlı kimlik doğrulama

## Kurulum ve Çalıştırma

1. [.NET SDK 10](https://dotnet.microsoft.com/download) kurulu olmalıdır.
2. Projeyi indirin:
   ```
   git clone https://github.com/edanr12/rehber-projesi.git
   cd rehber-projesi/RehberApp
   ```
3. Uygulamayı başlatın:
   ```
   dotnet run
   ```
   Veritabanı (`rehber.db`) ilk çalıştırmada otomatik oluşturulur.
4. Terminalde yazan adresi (örn. `http://localhost:5111`) tarayıcıda açın.

## İlk Kullanım

1. **Kayıt ol** sayfasında yönetici kodunu girerek yönetici hesabı açın.
2. Birimler ve Ünvanlar sayfalarından tanımlamaları yapın.
3. Rehbere kişileri ekleyin. Kişiler, rehberdeki e-postalarıyla kayıt olup giriş yapabilir.

## Proje Yapısı


RehberApp/
├── Controllers/   İstekleri yöneten sınıflar
├── Models/        Veri modelleri (Kisi, Birim, Unvan, Kullanici)
├── Data/          Veritabanı bağlantısı ve şifre yardımcısı
├── Migrations/    Veritabanı şema kayıtları
└── Views/         Sayfa görünümleri


## Notlar

Ödev projesi olarak geliştirilmiştir. E-posta sunucusu bulunmadığı için "şifremi unuttum" işlemi e-posta yerine güvenlik sorusuyla çalışır.