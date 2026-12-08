# NYP Ödevleri

## Hafta 1 — Evdeki Cihazları Yönetme
Cihazları listeleyen, yeni cihaz ekleyen ve cihazları açıp kapatan bir konsol uygulaması. Tüm cihazlar tek bir `Cihaz` sınıfından oluşturuldu, cihaz türü `CihazTuru` enum'u ile tutuldu.

## Hafta 2 — Cihaza Özel Ayarlar

### Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?
- `Cihaz` sınıfı **abstract** bir sınıfa dönüştürüldü. Artık doğrudan `new Cihaz(...)` ile nesne oluşturulamıyor, sadece tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak davranışlarını (`Ac()`, `Kapat()`, `BilgileriGoster()`) taşıyor.
- `CihazTuru` enum'u kaldırıldı. Cihazın türü artık hangi sınıftan oluşturulduğuyla belirleniyor.
- `BilgileriGoster()` metodu `virtual` yapıldı. Böylece alt sınıflar kendi özel bilgilerini ekleyebiliyor.

### Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
Her cihazın kendine özel özellikleri ve kuralları var: lambanın parlaklığı (1–100), klimanın hedef sıcaklığı (16–30 °C) bulunuyor, güvenlik sisteminin ise ek bir ayarı yok. Bunları tek bir sınıfta tutmak, her cihazda kullanılmayan alanlar ve tür kontrolleriyle dolu karmaşık bir kod demek olurdu.

Ayrı sınıflar sayesinde:
- Her cihaz yalnızca kendine ait özellikleri taşıyor.
- Ortak kod `Cihaz` sınıfında bir kez yazılıp kalıtımla paylaşılıyor.
- Tüm cihazlar yine tek bir `List<Cihaz>` içinde tutulabiliyor (polimorfizm). `BilgileriGoster()` çağrıldığında her cihaz kendi bilgisini gösteriyor.
- Yeni bir cihaz türü eklemek için mevcut kodu değiştirmeden yeni bir sınıf yazmak yeterli.

### IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?
`IAyarlanabilir` arayüzü "bu cihazın ayarlanabilir bir değeri var" anlamına geliyor. Lambanın parlaklığı ve klimanın hedef sıcaklığı ayarlanabildiği için bu iki sınıf arayüzü uyguluyor. Güvenlik sistemi yalnızca açılıp kapatılabildiği için arayüzü kullanmıyor.

Menüde "Cihaz Ayarla" seçildiğinde `cihaz is IAyarlanabilir` kontrolü yapılıyor. Böylece cihazın türüne tek tek bakmadan ayarlanıp ayarlanamayacağı anlaşılıyor, güvenlik sistemi seçilirse kullanıcıya ayarlanabilir olmadığı bildiriliyor.

## Hafta 3 — Bildirim Sistemi

### CihazYoneticisi neden oluşturuldu?
Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup arama, açma, kapatma ve ayarlama işlemlerini yapıyordu. Bir sınıfın bu kadar çok işi olması kodu karmaşıklaştırıyordu. `CihazYoneticisi` ile cihazlarla ilgili bütün işlemler tek bir sınıfta toplandı. Artık `Program` yalnızca kullanıcıdan bilgiyi alıp yöneticiye iletiyor. Yönetici metotları kimlik ve değeri parametre olarak aldığı için menü dışında başka yerlerden de kullanılabiliyor.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
`CihazYoneticisi` somut bir sınıf yerine `IBildirimServisi` arayüzünü kullanıyor. Böylece bildirimin konsola mı, SMS'e mi yoksa başka bir yere mi gittiğini bilmiyor, sadece `BildirimGonder()` metodunu çağırıyor. İleride `SmsBildirimServisi` gibi yeni bir servis eklendiğinde `CihazYoneticisi` sınıfında hiçbir değişiklik yapmak gerekmiyor.

### Bildirim servisi neden constructor üzerinden verilmektedir?
Yönetici bildirim servisini kendi içinde `new` ile oluşturursa o sınıfa bağımlı hale gelir. Servis dışarıdan, constructor ile verildiğinde (dependency injection) hangi servisin kullanılacağına `Main` karar veriyor. Bildirim yöntemini değiştirmek için yalnızca `Main`'deki tek satırı değiştirmek yeterli oluyor. Ayrıca constructor üzerinden verildiği için yönetici bildirim servisi olmadan oluşturulamıyor.

### Kullanılan SOLID prensipleri nelerdir?
- **S — Single Responsibility (Tek Sorumluluk):** Her sınıfın tek bir görevi var. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim göndermeyi yönetiyor. `Lamba`, `Klima` ve `GuvenlikSistemi` ise yalnızca kendi durumlarını tutuyor, bildirim veya ekran işleriyle ilgilenmiyor.
- **O — Open/Closed (Açık/Kapalı):** Sistem genişlemeye açık, değişikliğe kapalı. Yeni bir bildirim yöntemi ya da yeni bir cihaz türü eklemek için mevcut sınıfları değiştirmek yerine yeni bir sınıf yazmak yeterli.
- **L — Liskov Substitution (Yerine Geçme):** `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri `Cihaz` beklenen her yerde (ör. `List<Cihaz>`) sorunsuz kullanılabiliyor.
- **I — Interface Segregation (Arayüz Ayrımı):** Arayüzler küçük ve amaca özel tutuldu. `IAyarlanabilir` yalnızca ayarlanabilen cihazlarda (lamba, klima) kullanılıyor. Güvenlik sistemi kullanmayacağı bir metodu uygulamaya zorlanmıyor.
- **D — Dependency Inversion (Bağımlılığın Tersine Çevrilmesi):** `CihazYoneticisi` somut `KonsolBildirimServisi` sınıfına değil, `IBildirimServisi` soyutlamasına bağlı. Somut servis constructor üzerinden dışarıdan veriliyor.
