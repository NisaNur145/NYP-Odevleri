using System;
using System.Collections.Generic;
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
public class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public Cihaz? CihazBul(string kimlik)
    {
        return cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
    }

    public bool CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Aynı kimlikte 2 cihaz olamaz!");
            return false;
        }
        cihazlar.Add(cihaz);
        bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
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
        bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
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
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} {ayarlanabilir.AyarBilgisi} ayarlandı.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }
}

class Program
{
    public static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
        yonetici.CihazEkle(new Lamba("1", "Salon Lambası"));
        yonetici.CihazEkle(new Klima("2", "Salon Kliması"));
        yonetici.CihazEkle(new GuvenlikSistemi("3", "Güvenlik Sistemi"));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("------CİHAZ MENÜSÜ------");
            Console.WriteLine("1 = Cihaz Listeleme");
            Console.WriteLine("2 = Yeni Cihaz Ekleme");
            Console.WriteLine("3 = Cihaz Açma");
            Console.WriteLine("4 = Cihaz Kapatma");
            Console.WriteLine("5 = Cihaz Ayarla");
            Console.WriteLine("0 = Çıkış");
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

                    Console.WriteLine("1 = Lamba");
                    Console.WriteLine("2 = Klima");
                    Console.WriteLine("3 = Güvenlik Sistemi");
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
