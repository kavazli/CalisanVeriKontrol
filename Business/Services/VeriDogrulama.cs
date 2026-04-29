using System;
using System.Reflection.Emit;
using Microsoft.VisualBasic;
using System.Reflection;
using System.Linq;
using CalisanVeriKontrol.Core.Abstractions;

namespace CalisanVeriKontrol;

public class VeriDogrulama : IVeriDogrulama
{
    
    // bu kodun amacı, bir çalışan nesnesi ve o çalışana ait eksik alanların listesini tutan bir veri yapısı oluşturmaktır.
    public List<Core.Entities.Eksiklik> EksikAlanKontrol(List<Calisan> calisanlar, PropertyInfo[] props)
    {
        
        var eksikCalisanlar = calisanlar
            .AsParallel() 
            .Select(calisan => 
            {
                var eksikler = new List<string>(); 

                foreach (var p in props) 
                {
                    if (p.Name == nameof(Calisan.IstenAyrilmaTarihi) ||  //  İstenAyrilmaTarihini kontrol etmeme nedeni, bu alan bazen boş olabilir.
                        p.Name == nameof(Calisan.AsgariUcretli)  )       //  AsgariUcretli alanını kontrol etmeme nedeni,bu alan bazen boş olabilir.
                                        
                        continue;

                    object? value = p.GetValue(calisan); // bu kodun amacı, bir nesnenin belirli bir özelliğinin değerini dinamik olarak almak için kullanılır.               

                    if (value == null) 
                    {
                        eksikler.Add(p.Name);
                    }
                    else if (p.PropertyType == typeof(string) && string.IsNullOrWhiteSpace((string)value)) // bu kodun amacı, eğer değer bir string ise ve boş veya sadece boşluk karakterlerinden oluşuyorsa, bu özelliğin eksik olduğunu belirtmektir.
                    {
                        eksikler.Add(p.Name);
                    }
                    else if (Nullable.GetUnderlyingType(p.PropertyType) != null && value == null) // bu kodun amacı, eğer değer nullable bir tür ise ve null ise, bu özelliğin eksik olduğunu belirtmektir.
                    {
                        eksikler.Add(p.Name);
                    }
                }

                return new Core.Entities.Eksiklik(calisan, eksikler);
            })
            .Where(x => x.EksikAlanlar.Count > 0)  
            .ToList();

        return eksikCalisanlar;
    }



    // BU Metotun amacı, IBAN alanını kontrol etmek ve hataları listelemektir.
    public List<Core.Entities.Eksiklik> IbanKontrol(List<Calisan> calisanlar)
    {
        return calisanlar
            .AsParallel()
            .Where(c => !string.IsNullOrWhiteSpace(c.IBAN)) // IBAN boş olmayanları filtrele
            .Select(calisan =>
            {
                var eksikAlanlar = new List<string>();

                if (calisan.IBAN?.Length != 26)
                    eksikAlanlar.Add($"IBAN uzunluğu hatali. Beklenen: 26, Bulunan: {calisan.IBAN?.Length}");

                if (!calisan.IBAN.StartsWith("TR", StringComparison.OrdinalIgnoreCase))
                    eksikAlanlar.Add("IBAN 'TR' ile başlamalidir");

                if (!calisan.IBAN.All(c => char.IsLetterOrDigit(c)))
                    eksikAlanlar.Add("IBAN sadece harf ve rakam içermelidir");

                return new Core.Entities.Eksiklik(calisan, eksikAlanlar);
            })
            .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0) // Sadece hatası olan kayıtları al
            .ToList();
    }



    // Bu Metotun amacı, IBAN ile Banka Anahtarı ve Hesap Numarasının uyumlu olup olmadığını kontrol etmektir.
    public List<Core.Entities.Eksiklik> IbanHesapKontrol(List<Calisan> calisanlar)
    {

        return calisanlar
                .AsParallel()
                .Where(c => !string.IsNullOrWhiteSpace(c.IBAN) &&
                            !string.IsNullOrWhiteSpace(c.BankaAnahtari) &&
                            !string.IsNullOrWhiteSpace(c.BankaHesapNumarasi)) // IBAN, BankaAnahtari ve BankaHesapNumarasi boş olmayanları filtrele
                .Select(calisan =>
                {
                    var eksikAlanlar = new List<string>();



                    if(calisan.BankaAnahtari?.Length != 10)
                    {
                        eksikAlanlar.Add($"Banka Anahtari uzunluğu hatali. Beklenen: 10, Bulunan: {calisan.BankaAnahtari?.Length}");
                        return new Core.Entities.Eksiklik(calisan, eksikAlanlar);
                    }
                    var CalisanSubeKodu = calisan.BankaAnahtari?.Substring(6, 4);

                    
                    string calisanHesapKodu;

                    if (calisan.BankaHesapNumarasi.Length == 4)
                    {
                        calisanHesapKodu = $"000{calisan.BankaHesapNumarasi}";
                    }
                    else if (calisan.BankaHesapNumarasi.Length == 5)
                    {
                        calisanHesapKodu = $"00{calisan.BankaHesapNumarasi}";
                    }
                    else if (calisan.BankaHesapNumarasi.Length == 6)
                    {
                        calisanHesapKodu = $"0{calisan.BankaHesapNumarasi}";
                    }
                    else
                    {
                        calisanHesapKodu = calisan.BankaHesapNumarasi;
                    }


                    if (calisan.IBAN?.Length >= 26 &&
                        calisan.IBAN.Substring(15, 11) != $"{CalisanSubeKodu}{calisanHesapKodu}")
                    {
                        eksikAlanlar.Add($"IBAN ve Hesap Numarası uyumsuz");
                    }
                    
                    return new Core.Entities.Eksiklik(calisan, eksikAlanlar);

                })
               .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0) // Sadece hatası olan kayıtları al
               .ToList();

    }



    // Bu Metotun amacı, Çalışan Grubu ve Belge Türü Kodunun uyumlu olup olmadığını kontrol etmektir.
    public List<Core.Entities.Eksiklik> NormalEmekliKontrol(List<Calisan> calisanlar)
    {

        return calisanlar
                .AsParallel()
                .Where(c => !string.IsNullOrWhiteSpace(c.CalisanAltGrubu) &&
                            !string.IsNullOrWhiteSpace(c.BelgeTuruKodu))
                .Select(calisan =>
                {
                    var eksikAlanlar = new List<string>();

                    if (calisan.CalisanGrubu == "Emekli" && calisan.BelgeTuruKodu != "02")
                    {
                        eksikAlanlar.Add($"Emekli çalişanlar için Belge Turu Kodu '02' olmalidir.");
                    }
                    if (calisan.CalisanGrubu == "Normal" && calisan.BelgeTuruKodu != "01")
                    {
                        eksikAlanlar.Add($"Normal çalişanlar için Belge Turu Kodu '01' olmalidir.");
                    }
                    if (calisan.CalisanGrubu == "Stajyer" && calisan.BelgeTuruKodu != "99")
                    {
                        eksikAlanlar.Add($"Stajyer çalişanlar için Belge Turu Kodu '99' olmalidir.");
                    }
                    return new Core.Entities.Eksiklik(calisan, eksikAlanlar);

                })
                    .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0)
                    .ToList();// Sadece hatası olan kayıtları al
    }

    

    // Bu Metotun amacı, Asgari Ücretli alanının, Çalışanın Ücret Tutarına göre doğru işaretlenip işaretlenmediğini kontrol etmektir.
    public List<Core.Entities.Eksiklik> AsgariUcretKontrol(List<Calisan> calisanlar)
    {

        return calisanlar
            .AsParallel()
            .Where(c => c.OdemelerIcinUcretTuruTutari != 0)   // null kontrolü decimal için gerekli değil çünkü nullable değilse sıfır olur
            .Select(calisan =>
            {
                var eksikAlanlar = new List<string>();

                if (AUSabitleri.AUListesi().Contains(Convert.ToDecimal(calisan.OdemelerIcinUcretTuruTutari)))
                {
                    // Asgari ücretli çalışan ama X işaretlenmemiş
                    if (calisan.AsgariUcretli != "X")
                    {
                        eksikAlanlar.Add($"Asgari Ücretli çalişan için (Ücret: {calisan.OdemelerIcinUcretTuruTutari}) Asgari Ücretli alani 'X' olmalidir.");
                    }
                }
                else
                {
                    // Asgari ücretli değil ama alan boş değil
                    if (!string.IsNullOrEmpty(calisan.AsgariUcretli))
                    {
                        eksikAlanlar.Add($"Asgari Ücretli olmayan çalışan için (Ücret: {calisan.OdemelerIcinUcretTuruTutari}) Asgari Ücretli alanı boş olmalıdır. Şu anki değer: '{calisan.AsgariUcretli}'");
                    }
                }
                return new Core.Entities.Eksiklik(calisan, eksikAlanlar);
            })
            .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0) // Sadece hatası olan kayıtları al
            .ToList();
    }
    

    
    // Bu Metotun amacı, Çalışanın Ücret Türü ve Ücret Tutarının uyumlu olup olmadığını kontrol etmektir.
    public List<Core.Entities.Eksiklik> UcretKontrol(List<Calisan> calisanlar)
    {
        return calisanlar
            .AsParallel()
            .Where(c => c.OdemelerIcinUcretTuruTutari != 0)   // null kontrolü decimal için gerekli değil çünkü nullable değilse sıfır olur
            .Select(calisan =>
            {
                var eksikAlanlar = new List<string>();

                if (calisan.OdemelerIcinUcretTuruTutari < AUSabitleri.AylikNet && calisan.OdemelerIcinUcretTuruTutari != AUSabitleri.StajyerAylikUcret)
                {
                    if (calisan.UcretTuru != "Günlük Net Ücret")
                    {
                        eksikAlanlar.Add("Çalişanin Ücret Türü 'Günlük Net Ücret' olmalidir");
                    }
                }
                else
                {
                    
                    if (calisan.UcretTuru != "Aylık Net Ücret")
                    {
                        eksikAlanlar.Add("Çalişanin Ücret Türü 'Aylik Net Ücret' olmalidir");
                    }
                    
                }
                return new Core.Entities.Eksiklik(calisan, eksikAlanlar);
            })
            .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0) // Sadece hatası olan kayıtları al
            .ToList();
    }

   

    public List<Core.Entities.Eksiklik> Direkt_Indirek_Kontrol(List<Calisan> calisanlar)
    {
        return calisanlar
            .AsParallel()
            .Where(c => !string.IsNullOrWhiteSpace(c.IstihdamKosullari) &&
                        !string.IsNullOrWhiteSpace(c.DE)) // IstihdamKosullari ve Direkt_Indirek boş olmayanları filtrele
            .Select(calisan =>
            {
                var eksikAlanlar = new List<string>();

                if (calisan.IstihdamKosullari.Contains("730") && calisan.DE != "INDIRECT")
                {
                    eksikAlanlar.Add("Çalişanin Istihdam Kosullari '730' içeriyor ise DE alanı 'INDIRECT' olmalidir");
                }
                else if (calisan.IstihdamKosullari.Contains("720") && calisan.DE != "DIRECT")
                {
                    eksikAlanlar.Add("Çalişanin Istihdam Kosullari '720' içeriyor ise DE alanı 'DIRECT' olmalidir");
                }
                return new Core.Entities.Eksiklik(calisan, eksikAlanlar);
            })
            .Where(eksiklik => eksiklik.EksikAlanlar.Count > 0) // Sadece hatası olan kayıtları al
            .ToList();
    }


}