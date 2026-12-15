# Rota — Öğrenci Takip ve Koçluk Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. YKS gibi sınavlara hazırlanan öğrencilerin çalışma programlarını, günlük soru takiplerini, deneme sonuçlarını ve koçluk süreçlerini tek bir Windows masaüstü uygulamasında yönetmelerini sağlar. Yapay zekâ (Gemini) ile konu bazlı soru üretilir ve uygulama içinde çözülür.

## Kullanıcı rolleri

| Rol | Neler yapabilir |
|---|---|
| Öğrenci | Program ve görevlerini yönetir, günlük soru çalışmasını kaydeder, deneme sonucu girer (net otomatik hesaplanır), konu ilerlemesini işaretler, hata defteri tutar, yapay zekâ ile soru üretip çözer |
| Koç | Kendisine atanmış öğrencileri ve çalışmalarını görür, koçluk notu ve duyuru ekler |
| Yönetici | Kullanıcıları yönetir, koç atar, ders ve konuları tanımlar |

## Teknolojiler

- C# / .NET 10, Windows Forms, Visual Studio 2026
- DevExpress WinForms 26.1 (GridControl, XtraForm ve diğer kontroller)
- Entity Framework Core 10 + SQLite
- Google Gemini API (HttpClient ile)
- Git ve GitHub

## Mimari

Üç katmanlı yapı; her katman ayrı bir proje:

- `OgrenciTakip.UI`: formlar ve kullanıcı etkileşimi (DevExpress)
- `OgrenciTakip.Business`: iş kuralları, rol/yetki kontrolü, servisler
- `OgrenciTakip.Data`: varlıklar (entity), `AppDbContext`, migration'lar

Kullanılan OOP kavramları:

| Kavram | Örnek |
|---|---|
| Kapsülleme | `UserSession` (rol bilgisi dışarıya kapalı), doğrulama sınıfları |
| Kalıtım | `BaseEntity` ve ondan türeyen tüm varlıklar |
| Arayüz ve çok biçimlilik | `IExamScoringStrategy` ve üç net hesaplama sınıfı, servis arayüzleri (`IAuthService` vb.) |
| Koleksiyonlar ve generic yapılar | `List<T>`, `Dictionary<TKey, TValue>`, `IReadOnlyList<T>` |
| İstisna yönetimi | `UnauthorizedAccessException`, `try/catch` ile kullanıcıya Türkçe mesaj |

## Kurulum ve çalıştırma

Gereksinimler: Windows 10/11, .NET 10 SDK (ya da Visual Studio 2026), DevExpress WinForms 26.1 (30 günlük deneme sürümü: devexpress.com/products/try).

    git clone https://github.com/aminecyigit-bot/OgrenciTakipSistemi.git
    cd OgrenciTakipSistemi
    dotnet build
    dotnet run --project OgrenciTakip.UI

Veritabanı dosyası ilk çalıştırmada migration ile otomatik oluşur: `%LOCALAPPDATA%\OgrenciTakip\ogrencitakip.db`. Depoya veritabanı dosyası eklenmez.

## Yapay zekâ özelliği (Gemini)

Anahtar depoda tutulmaz. Kendi anahtarını ortam değişkeni olarak tanımla (terminali ya da Visual Studio'yu yeniden başlat):

    setx GEMINI_API_KEY "kendi-anahtarin"

Ortam değişkeni yoksa AI ekranındaki anahtar kutusuna yapıştırabilirsin.

## Demo hesaplar

Yalnızca yerel test verisidir, gerçek kullanıcı bilgisi değildir. İlk çalıştırmada otomatik oluşturulur.

| Rol | E-posta | Parola |
|---|---|---|
| Yönetici | admin@ogrenci.local | Admin123! |
| Koç | koc@ogrenci.local | Coach123! |
| Öğrenci | ogrenci@ogrenci.local | Student123! |

## Güvenlik

- Parolalar PBKDF2 ile özetlenerek saklanır, düz metin tutulmaz.
- 5 hatalı girişten sonra kısa süreli kilit uygulanır.
- Yetki kontrolü yalnızca menüde değil, servis katmanında da yapılır.
- `.db` dosyaları ve gizli bilgiler `.gitignore` ile repo dışında tutulur.

## Yapay zekâ araç kullanımı

Projenin analiz, planlama, mimari tasarım, geliştirme, hata ayıklama, test ve dokümantasyon süreçlerinde yapay zekâ destekli araçlardan yararlanılmıştır.

- **ChatGPT (OpenAI):** Proje gereksinimlerinin analiz edilmesi, teknik yol haritasının oluşturulması, yazılım mimarisinin değerlendirilmesi, geliştirme adımlarının planlanması, C# ve .NET teknolojileriyle ilgili teknik rehberlik, hata çözümleme ve dokümantasyon hazırlama süreçlerinde kullanılmıştır.
- **Claude (Anthropic):** Proje kapsamının ve gereksinimlerinin değerlendirilmesi, mimari tasarım, teknik kararların incelenmesi, kodlama sürecinde rehberlik ve dokümantasyon çalışmalarında kullanılmıştır.
- **Google Gemini:** Kodlama sürecinde teknik destek, hata çözümleme ve JSON tabanlı soru üretimi çalışmalarında kullanılmıştır. Ayrıca projenin yapay zekâ destekli soru üretimi ve çözümü özelliği, Google Gemini API üzerinden C# `HttpClient` kullanılarak uygulamaya entegre edilmiştir.

Yapay zekâ araçlarından alınan öneriler proje gereksinimleri ve belirlenen mimari kurallar doğrultusunda değerlendirilmiş ve uyarlanmıştır. Üretilen kodların projeye entegrasyonu, test edilmesi ve doğrulanması geliştirici tarafından gerçekleştirilmiştir.

**Not:** ChatGPT, Claude ve Gemini geliştirme sürecinde yardımcı araçlar olarak kullanılmıştır. Uygulamanın çalışma zamanındaki yapay zekâ sağlayıcısı Google Gemini API'dir.## Ekran görüntüleri

Ekran görüntüleri `docs/screenshots` klasörüne eklenecektir.
