# Akıllı Ev Simülatörü — NYP Ödevleri

Nesne Yönelimli Programlama dersi kapsamında 4 hafta boyunca adım adım geliştirilen, C# ile yazılmış bir konsol uygulaması.

## Projenin Amacı
Evdeki akıllı cihazları (lamba, klima, güvenlik sistemi) tek bir yerden yöneten bir simülatör geliştirmek ve bunu yaparken nesne yönelimli programlama kavramlarını ve SOLID prensiplerini uygulamak.

## Temel Özellikler
- Cihazları listeleme, yeni cihaz ekleme, cihaz açma ve kapatma
- Lambanın parlaklığını (%1–100) ve klimanın hedef sıcaklığını (16–30 °C) ayarlama; geçersiz değerde eski ayar korunur
- Yapılan her işlemden sonra bildirim gönderme
- Hazır otomasyon senaryoları: **Evden Çıkış** (lambalar ve klimalar kapanır, güvenlik sistemi açılır) ve **Gece** (lambalar kapanır, klima 25 °C'ye ayarlanır, güvenlik sistemi açılır)
- Önemli işlemleri tarih ve saatiyle `islem_gecmisi.txt` dosyasına kaydetme ve menüden görüntüleme; kayıtlar program yeniden açıldığında da korunur
- Hatalı girişlerde (olmayan kimlik, aynı kimlik, geçersiz değer, kapalı veya ayarlanamayan cihaz, geçersiz menü/senaryo seçimi, sayı yerine metin) program çökmeden kullanıcıyı bilgilendirir

## Kullanılan OOP Kavramları
- **Sınıf ve nesne:** Her cihaz türü bir sınıf, evdeki her cihaz bir nesne.
- **Kapsülleme (Encapsulation):** `AcikMi`, `Parlaklik`, `HedefSicaklik` gibi alanlar `private set` ile korunuyor, yalnızca metotlarla ve kurallara uygun şekilde değiştirilebiliyor. Cihaz listesi `CihazYoneticisi` içinde private tutuluyor, dışarıya sadece okunabilir (`IReadOnlyList`) açılıyor.
- **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi`, ortak özellikleri taşıyan `Cihaz` sınıfından türüyor.
- **Soyutlama (Abstraction):** `Cihaz` bir abstract sınıf; `IAyarlanabilir`, `IBildirimServisi`, `IKayitServisi` ve `ISenaryo` arayüzleri davranışları tanımlıyor.
- **Çok biçimlilik (Polymorphism):** Bütün cihazlar tek bir `List<Cihaz>` içinde tutuluyor ve `BilgileriGoster()` her cihazda kendi bilgisini gösteriyor (`virtual`/`override`). Senaryolar da `ISenaryo` üzerinden aynı şekilde çalıştırılıyor.

## Kullanılan SOLID Prensipleri
- **S — Single Responsibility:** `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimleri, `DosyaKayitServisi` dosya işlemlerini yönetiyor. Cihaz sınıfları yalnızca kendi durumlarını tutuyor.
- **O — Open/Closed:** Yeni bir senaryo, bildirim yöntemi veya cihaz türü eklemek için mevcut sınıfları değiştirmek yerine yeni bir sınıf yazmak yeterli.
- **L — Liskov Substitution:** Alt cihaz sınıfları `Cihaz` beklenen her yerde sorunsuz kullanılabiliyor.
- **I — Interface Segregation:** Arayüzler küçük ve amaca özel. `IAyarlanabilir` yalnızca lamba ve klimada var, güvenlik sistemi kullanmayacağı bir metodu uygulamaya zorlanmıyor.
- **D — Dependency Inversion:** `CihazYoneticisi` somut sınıflara değil `IBildirimServisi` ve `IKayitServisi` arayüzlerine bağlı. Servisler constructor üzerinden dışarıdan veriliyor.

## Programın Çalıştırılması
Bilgisayarda [.NET SDK](https://dotnet.microsoft.com/download) kurulu olmalıdır.

```
git clone https://github.com/NisaNur145/NYP-Odevleri.git
cd NYP-Odevleri/Hafta4
dotnet run
```
Önceki haftaların sürümlerini çalıştırmak için `Hafta 1`, `Hafta2` veya `Hafta3` klasörüne girip `dotnet run` yazmak yeterli. İşlem geçmişi, programın çalıştırıldığı klasörde `islem_gecmisi.txt` dosyasına kaydedilir.

---
## Uygulama Ekran Görüntüleri (Final Kontrolü)

### 1. Salon Lambasını Açma
![Salon Lambası Açma](./Ekran%20Görüntüleri/3.png)

### 2. Lambanın Parlaklığını %70 Yapma
![Lamba Parlaklık Ayarı](./Ekran%20Görüntüleri/2.png)

### 3. Salon Klimasını Açma
![Salon Kliması Açma](./Ekran%20Görüntüleri/4.png)

### 4. Salon Kliması Sıcaklığını 22 °C Yapma
![Klima Sıcaklık Ayarı](./Ekran%20Görüntüleri/5.png)

### 5. Evden Çıkış Senaryosunu Çalıştırma (Cihaz Kapanış ve Güvenlik Kontrolü)
![Evden Çıkış Senaryosu](./Ekran%20Görüntüleri/6.png)

### 6. İşlem Geçmişini Görüntüleme
![İşlem Geçmişi](./Ekran%20Görüntüleri/1.png)

# Haftalık Gelişim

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

## Hafta 4 — Otomasyon Senaryoları ve Final Sürüm
- Senaryolar için `ISenaryo` arayüzü ve bunu uygulayan `EvdenCikisSenaryosu` ile `GeceSenaryosu` sınıfları eklendi. Program hangi senaryonun çalıştığını bilmiyor, senaryoları bir `List<ISenaryo>` içinden seçip arayüz üzerinden çalıştırıyor.
- Senaryolar cihazları doğrudan değil `CihazYoneticisi` üzerinden değiştiriyor. Böylece senaryodaki her işlem için de bildirim gönderiliyor ve kayıt tutuluyor.
- Dosya işlemleri için `IKayitServisi` arayüzü ve `DosyaKayitServisi` sınıfı eklendi. Kayıtlar dosyanın sonuna ekleniyor, dosya yoksa program çökmeden "Henüz kayıt bulunmamaktadır." mesajı veriyor.
