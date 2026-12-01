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
