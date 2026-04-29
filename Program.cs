using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CalisanVeriKontrol;

class Program
{
    static void Main(string[] args)
    {

        string excelIsmi = args[0];
        string excelYolu = $@"C://Users//gokhan.kaya//OneDrive - Aster Textile//Desktop//İNDİRME KLASÖRÜ//SapDowoland//{excelIsmi}";


        string eskiDosya = Path.Combine(Directory.GetCurrentDirectory(), "EksikAlanlar.txt");

        if (File.Exists(eskiDosya))
        {
            File.Delete(eskiDosya);
            Console.WriteLine("Önceki 'EksikAlanlar.txt' dosyası silindi.");
        }

        // 1) Excel -> List<Calisan>
        var excel = new ExcelDonustur();
        excel.ExceldenCalisanlariGetir(excelYolu);
        var calisanlar = excel.Calisanlar;

        // 2) Doğrulama (tek nesne, çok kontrol)
        var dogrulama = new VeriDogrulama();
        var props = typeof(Calisan).GetProperties();

        var eksik = dogrulama.EksikAlanKontrol(calisanlar, props);
        var iban = dogrulama.IbanKontrol(calisanlar);
        var ibanHesap = dogrulama.IbanHesapKontrol(calisanlar);
        var normalEmekli = dogrulama.NormalEmekliKontrol(calisanlar);
        var asgari = dogrulama.AsgariUcretKontrol(calisanlar);
        var ucret = dogrulama.UcretKontrol(calisanlar);
        var direktIndirek = dogrulama.Direkt_Indirek_Kontrol(calisanlar);

        // 3) Yazdır
        Yazdir  Yazdir = new Yazdir();
        Yazdir.TxtYaz(eksik, iban, ibanHesap, normalEmekli, asgari, ucret, direktIndirek);
        Console.WriteLine("Bitti. 'EksikAlanlar.txt' yazıldı.");
    }
}
