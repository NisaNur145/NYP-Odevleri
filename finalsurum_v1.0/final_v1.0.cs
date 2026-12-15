using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM] {mesaj}");
    }
}

public interface IKayitServisi
{
    void Kaydet(string mesaj);
    List<string> GecmisiOku();
}
public class DosyaKayitServisi : IKayitServisi
{
    private readonly string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu)
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string mesaj)
    {
        try
        {
            string satir = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {mesaj}";
            File.AppendAllText(dosyaYolu, satir + Environment.NewLine);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Uyarı: İşlem kaydedilemedi ({ex.Message})");
        }
    }

    public List<string> GecmisiOku()
    {
        if (!File.Exists(dosyaYolu))
        {
            return new List<string>();
        }
        try
        {
            return File.ReadAllLines(dosyaYolu).ToList();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Uyarı: İşlem geçmişi okunamadı ({ex.Message})");
            return new List<string>();
        }
    }
}

public interface IAyarlanabilir
{
    void Ayarla(int deger);
    string AyarBilgisi { get; }   
}

public abstract class Cihaz
{
    public string Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(string kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Tür: {GetType().Name}");
        Console.WriteLine($"Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public string AyarBilgisi => $"%{Parlaklik} parlaklığa";

    public void Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            throw new ArgumentException("Parlaklık 1 ile 100 arasında olmalıdır!");
        }
        Parlaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public string AyarBilgisi => $"{HedefSicaklik} dereceye";

    public void Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            throw new ArgumentException("Hedef sıcaklık 16 ile 30 arasında olmalıdır!");
        }
        HedefSicaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad) { }
}

public interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

public class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (var cihaz in yonetici.Cihazlar)
        {
            if (cihaz is GuvenlikSistemi)
            {
                if (!cihaz.AcikMi) yonetici.CihazAc(cihaz.Kimlik);
            }
            else if (cihaz.AcikMi)
            {
                yonetici.CihazKapat(cihaz.Kimlik);
            }
        }
    }
}

public class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (var cihaz in yonetici.Cihazlar)
        {
            if (cihaz is Klima)
            {
                if (!cihaz.AcikMi) yonetici.CihazAc(cihaz.Kimlik);
                yonetici.CihazAyarla(cihaz.Kimlik, 25);
            }
            else if (cihaz is GuvenlikSistemi)
            {
                if (!cihaz.AcikMi) yonetici.CihazAc(cihaz.Kimlik);
            }
            else if (cihaz.AcikMi)
            {
                yonetici.CihazKapat(cihaz.Kimlik);
            }
        }
    }
}

public class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;
    private readonly IKayitServisi kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;
    }

    public IReadOnlyList<Cihaz> Cihazlar => cihazlar;

    private void IslemTamamlandi(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public Cihaz? CihazBul(string kimlik)
    {
        return cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
    }

    public void BaslangicCihaziEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) == null)
        {
            cihazlar.Add(cihaz);
        }
    }

    public bool CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Aynı kimlikte 2 cihaz olamaz!");
            return false;
        }
        cihazlar.Add(cihaz);
        IslemTamamlandi($"{cihaz.Ad} eklendi.");
        return true;
    }

    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz yok.");
            return;
        }
        foreach (var cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(string kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
            return;
        }
        if (cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten açık!");
            return;
        }
        cihaz.Ac();
        IslemTamamlandi($"{cihaz.Ad} açıldı.");
    }

    public void CihazKapat(string kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
            return;
        }
        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapalı!");
            return;
        }
        cihaz.Kapat();
        IslemTamamlandi($"{cihaz.Ad} kapatıldı.");
    }

    public void CihazAyarla(string kimlik, int deger)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
            return;
        }
        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değil!");
            return;
        }
        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} açık değil. Önce cihazı açın.");
            return;
        }

        try
        {
            ayarlanabilir.Ayarla(deger);
            IslemTamamlandi($"{cihaz.Ad} {ayarlanabilir.AyarBilgisi} ayarlandı.");
        }
        catch (ArgumentException ex)
        {
            // geçersiz değerde eski değer korunur
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(this);
        IslemTamamlandi($"{senaryo.Ad} senaryosu çalıştırıldı.");
    }
}

class Program
{
    public static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        yonetici.BaslangicCihaziEkle(new Lamba("1", "Salon Lambası"));
        yonetici.BaslangicCihaziEkle(new Klima("2", "Salon Kliması"));
        yonetici.BaslangicCihaziEkle(new GuvenlikSistemi("3", "Güvenlik Sistemi"));

        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("------CİHAZ MENÜSÜ------");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Çalıştır");
            Console.WriteLine("7 - İşlem Geçmişini Göster");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Yapmak istediğiniz işlem: ");
            string secim = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    yonetici.CihazlariListele();
                    break;

                case "2":
                {
                    Console.Write("Cihazın kimliğini giriniz: ");
                    string kimlik = Console.ReadLine() ?? "";
                    while (yonetici.CihazBul(kimlik) != null)
                    {
                        Console.Write("Aynı kimlikte 2 cihaz olamaz! Yeniden giriniz: ");
                        kimlik = Console.ReadLine() ?? "";
                    }

                    Console.Write("Cihazın adını giriniz: ");
                    string ad = Console.ReadLine() ?? "";

                    Console.WriteLine("1 - Lamba");
                    Console.WriteLine("2 - Klima");
                    Console.WriteLine("3 - Güvenlik Sistemi");
                    Console.Write("Eklemek istediğiniz cihaz türü: ");
                    string tur = Console.ReadLine() ?? "";

                    Cihaz? yeniCihaz = tur switch
                    {
                        "1" => new Lamba(kimlik, ad),
                        "2" => new Klima(kimlik, ad),
                        "3" => new GuvenlikSistemi(kimlik, ad),
                        _ => null
                    };

                    if (yeniCihaz == null)
                        Console.WriteLine("Geçersiz tür seçimi! Cihaz eklenmedi.");
                    else
                        yonetici.CihazEkle(yeniCihaz);
                    break;
                }

                case "3":
                    Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                    yonetici.CihazAc(Console.ReadLine() ?? "");
                    break;

                case "4":
                    Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                    yonetici.CihazKapat(Console.ReadLine() ?? "");
                    break;

                case "5":
                {
                    Console.Write("Ayarlamak istediğiniz cihazın kimliğini giriniz: ");
                    string kimlik = Console.ReadLine() ?? "";
                    Console.Write("Yeni değeri giriniz: ");
                    if (!int.TryParse(Console.ReadLine(), out int deger))
                    {
                        Console.WriteLine("Lütfen bir sayı giriniz!");
                        break;
                    }
                    yonetici.CihazAyarla(kimlik, deger);
                    break;
                }

                case "6":
                {
                    for (int i = 0; i < senaryolar.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
                    }
                    Console.Write("Çalıştırmak istediğiniz senaryo: ");
                    if (int.TryParse(Console.ReadLine(), out int no) && no >= 1 && no <= senaryolar.Count)
                    {
                        yonetici.SenaryoCalistir(senaryolar[no - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz senaryo seçimi!");
                    }
                    break;
                }

                case "7":
                {
                    List<string> gecmis = kayitServisi.GecmisiOku();
                    if (gecmis.Count == 0)
                    {
                        Console.WriteLine("Henüz kayıt bulunmamaktadır.");
                    }
                    else
                    {
                        Console.WriteLine("------İŞLEM GEÇMİŞİ------");
                        foreach (string satir in gecmis)
                        {
                            Console.WriteLine(satir);
                        }
                    }
                    break;
                }

                case "0":
                    Console.WriteLine("Program kapatılıyor!");
                    return;

                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }
    }
}
