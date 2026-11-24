using System;
using System.Collections.Generic;
using System.Linq;

public enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

public class Cihaz
{
    public string Kimlik { get; set; }
    public string Ad { get; set; }
    public CihazTuru Tur { get; set; }
    public bool AcikMi { get; set; }

    public Cihaz(string kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public void Ac()
    {
        if (!AcikMi)
        {
            AcikMi = true;
            Console.WriteLine($"{Ad} ({Tur}) açıldı.");
        }
        else
        {
            Console.WriteLine($"{Ad} ({Tur}) zaten açık!");
        }
    }

    public void Kapat()
    {
        if (AcikMi)
        {
            AcikMi = false;
            Console.WriteLine($"{Ad} ({Tur}) kapatıldı.");
        }
        else
        {
            Console.WriteLine($"{Ad} ({Tur}) zaten kapalı!");
        }
    }

    public void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Tür: {Tur}");
        Console.WriteLine($"Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

class Program
{
    public static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Cihaz("1", "Salon Lambası", CihazTuru.Lamba),
            new Cihaz("2", "Yatak Odası Kliması", CihazTuru.Klima),
            new Cihaz("3", "Kapı Alarmı", CihazTuru.GuvenlikSistemi)
        };

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("------CİHAZ MENÜSÜ------");
            Console.WriteLine("1 = Cihaz Listeleme");
            Console.WriteLine("2 = Yeni Cihaz Ekleme");
            Console.WriteLine("3 = Cihaz Açma");
            Console.WriteLine("4 = Cihaz Kapatma");
            Console.WriteLine("0 = Çıkış");
            Console.Write("Yapmak istediğiniz işlem: ");
            string secim = Console.ReadLine();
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
                    string kimlik = Console.ReadLine();
                    while (cihazlar.Any(c => c.Kimlik == kimlik))
                    {
                        Console.Write("Aynı kimlikte 2 cihaz olamaz! Yeniden giriniz: ");
                        kimlik = Console.ReadLine();
                    }

                    Console.Write("Cihazın adını giriniz: ");
                    string ad = Console.ReadLine();

                    Console.Write("Cihazın türünü giriniz (Lamba, Klima, GuvenlikSistemi): ");
                    CihazTuru tur;
                    while (!Enum.TryParse(Console.ReadLine(), true, out tur) || !Enum.IsDefined(typeof(CihazTuru), tur))
                    {
                        Console.Write("Geçersiz tür! Lamba, Klima veya GuvenlikSistemi giriniz: ");
                    }

                    cihazlar.Add(new Cihaz(kimlik, ad, tur));
                    Console.WriteLine($"{ad} eklendi.");
                    break;
                }

                case "3":
                {
                    Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                    string kimlik = Console.ReadLine();
                    bool bulundu = false;
                    foreach (var eleman in cihazlar)
                    {
                        if (eleman.Kimlik == kimlik)
                        {
                            eleman.Ac();
                            bulundu = true;
                        }
                    }
                    if (!bulundu)
                    {
                        Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
                    }
                    break;
                }

                case "4":
                {
                    Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                    string kimlik = Console.ReadLine();
                    bool bulundu = false;
                    foreach (var eleman in cihazlar)
                    {
                        if (eleman.Kimlik == kimlik)
                        {
                            eleman.Kapat();
                            bulundu = true;
                        }
                    }
                    if (!bulundu)
                    {
                        Console.WriteLine("Girdiğiniz kimlikte cihaz bulunamadı!");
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
