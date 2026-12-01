using System;
using System.Collections.Generic;
public interface IAyarlanabilir
{
    public void Ayarla(int deger);
}

public abstract class Cihaz
{
    public string Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; set; }

    public Cihaz(string kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        if (!AcikMi)
        {
            AcikMi = true;
            Console.WriteLine($"{Ad} ({GetType().Name}) açıldı.");
        }
        else
        {
            Console.WriteLine($"{Ad} ({GetType().Name}) zaten açık!");
        }
    }

    public void Kapat()
    {
        if (AcikMi)
        {
            AcikMi = false;
            Console.WriteLine($"{Ad} ({GetType().Name}) kapatıldı.");
        }
        else
        {
            Console.WriteLine($"{Ad} ({GetType().Name}) zaten kapalı!");
        }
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
    public decimal Parlaklik{get;private set;}
    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik=50;
    }
    public void Ayarla(int deger)
    {
        if (AcikMi)
        {
            if(deger<1 || deger > 100)
            {
                throw new ArgumentException("Parlaklık 1 ile 100 arasında olmalıdır!");
            }
            else
            {
                Parlaklik=deger;
                Console.WriteLine($"Parlaklik {deger} degerine ayarlandı!");
            }
        }
        else
        {
            Console.WriteLine($"{Ad} cihazı açık değil. Önce cihazı açın");
        }
    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklik: {Parlaklik}");
    }
}
public class Klima : Cihaz, IAyarlanabilir
{
    public decimal HedefSicaklik{get; private set;}
    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik=24;
    }
    public void Ayarla(int deger)
    {
        if (AcikMi)
        {
            if(deger<16 || deger > 30)
            {
                throw new ArgumentException("Hedef sıcaklık 16 ile 30 arasında olmalıdır!");
            }
            else
            {
                HedefSicaklik=deger;
                Console.WriteLine($"Hedef Sıcaklık {deger} degerine ayarlandı!");
            }
        }
        else
        {
            Console.WriteLine($"{Ad} cihazı açık değil. Önce cihazı açın");
        }
    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sıcaklık: {HedefSicaklik}");
    }
}
public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad){}
}
class Program
{
    static Cihaz? CihazBul(List<Cihaz> cihazlar, string kimlik)
    {
        return cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
    }
    public static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba("1", "Salon Lambası"),
            new Klima("2", "Yatak Odası Kliması"),
            new GuvenlikSistemi("3", "Kapı Alarmı")
        };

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
            string secim = Console.ReadLine()?? "";
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                {
                    if (cihazlar.Count == 0)
                    {
                        Console.WriteLine("Kayıtlı cihaz yok.");
                    }
                    foreach (var eleman in cihazlar)
                    {
                        eleman.BilgileriGoster();
                    }
                    break;
                }

                case "2":
                {
                    Console.Write("Cihazın kimliğini giriniz: ");
                    string kimlik = Console.ReadLine()?? "";
                    while (CihazBul(cihazlar,kimlik)!=null)
                    {
                        Console.Write("Aynı kimlikte 2 cihaz olamaz! Yeniden giriniz: ");
                        kimlik = Console.ReadLine()?? "";
                    }

                    Console.Write("Cihazın adını giriniz: ");
                    string ad = Console.ReadLine()?? "";
                    Console.WriteLine("1 Lamba");
                    Console.WriteLine("2 Klima");
                    Console.WriteLine("3 Güvenlik Sistemi");
                    Console.Write("Eklemek istediğiniz cihaz Turu: ");
                    string cihazTuru = Console.ReadLine()?? "";
                    Console.WriteLine();
                    Cihaz? yeniCihaz = null;
                    switch (cihazTuru)
                    {
                        case "1":
                            yeniCihaz = new Lamba(kimlik, ad);
                            break;
                        case "2":
                            yeniCihaz = new Klima(kimlik, ad);
                            break;
                        case "3":
                            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                            break;
                        default:
                            Console.WriteLine("Geçersiz tür seçimi!");
                            break;
                    }
                     if (yeniCihaz != null)
                    {
                        cihazlar.Add(yeniCihaz);
                        Console.WriteLine($"{ad} eklendi.");
                    }
                    break;
                }

                case "3":
                {
                    Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                    Cihaz? cihaz = CihazBul(cihazlar, Console.ReadLine()?? "");
                    if (cihaz == null)
                        Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
                    else
                        cihaz.Ac();
                    break;
                }

                case "4":
                {
                    Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                    Cihaz? cihaz = CihazBul(cihazlar, Console.ReadLine()?? "");
                    if (cihaz == null)
                        Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
                    else
                        cihaz.Kapat();
                    break;
                }
                case "5":
                {
                    Console.Write("Ayarlamak istediğiniz cihazın kimliğini giriniz: ");
                    Cihaz? cihaz = CihazBul(cihazlar, Console.ReadLine()?? "");
                    if (cihaz == null)
                    {
                        Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
                        break;
                    }
                    if (cihaz is IAyarlanabilir ayarlanabilir)
                    {
                        if (!cihaz.AcikMi)
                        {
                            Console.WriteLine($"{cihaz.Ad} açık değil. Önce cihazı açın.");
                            break;
                        }
                        Console.Write("Yeni değeri giriniz: ");
                        if (!int.TryParse(Console.ReadLine()?? "", out int deger))
                        {
                            Console.WriteLine("Lütfen bir sayı giriniz!");
                            break;
                        }

                        try
                        {
                            ayarlanabilir.Ayarla(deger);
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Hata: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değil!");
                    }
                    break;
                }    
                case "0":
                {
                    Console.WriteLine("Program kapatılıyor!");
                    return;
                }

                default:
                {
                    Console.WriteLine("Geçersiz seçim!");
                    break;
                }
            }
        }
    }
}
