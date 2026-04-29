using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using OfficeOpenXml;

namespace CalisanVeriKontrol;

public class ExcelDonustur
{
    private List<Calisan> _calisanlar;    
    public List<Calisan> Calisanlar => _calisanlar; 
    

    public ExcelDonustur()
    {
        _calisanlar = new List<Calisan>();
    }
    
    
    public ExcelDonustur(string dosyaYolu) : this() 
    {
        ExceldenCalisanlariGetir(dosyaYolu);
    }
    
    public void ExceldenCalisanlariGetir(string dosyaYolu) 
    {
        _calisanlar.Clear(); 
        FileInfo dosya = new FileInfo(dosyaYolu); 
        if (!dosya.Exists) 
            throw new FileNotFoundException("Excel dosyasi bulunamadi.", dosyaYolu); 

        // EPPlus kütüphanesi için lisans bağlamını ayarla
        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        
        using (var paket = new ExcelPackage(dosya)) 
        {
            
            var sayfa = paket.Workbook.Worksheets[0];

            int satirSayisi = sayfa.Dimension.Rows;
            
            for (int satir = 2; satir <= satirSayisi; satir++)
            {
                var calisan = new Calisan();
            
                calisan.PersonelNumarasi = sayfa.Cells[satir, 1].Text;
                calisan.AdiSoyadi = sayfa.Cells[satir, 2].Text;
                calisan.SgkNo = sayfa.Cells[satir, 3].Text;
                calisan.TCKimlikNumarasi = sayfa.Cells[satir, 4].Text;
                calisan.IseGirisTarihi = Convert.ToString(sayfa.Cells[satir, 5].Text);
                calisan.IstenAyrilmaTarihi = Convert.ToString(sayfa.Cells[satir, 6].Text);
                calisan.PersonelAltAlani = sayfa.Cells[satir, 7].Text;
                calisan.OrganizasyonBirimi = sayfa.Cells[satir, 8].Text;
                calisan.Pozisyon = sayfa.Cells[satir, 9].Text;
                calisan.CalisanAltGrubu = sayfa.Cells[satir, 10].Text;
                calisan.UcretTuru = sayfa.Cells[satir, 11].Text;
                var cellValue = sayfa.Cells[satir, 12].Value;
                if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                {
                    calisan.OdemelerIcinUcretTuruTutari = null; // ✅ boş hücre ise null
                }
                else
                {
                    calisan.OdemelerIcinUcretTuruTutari = Convert.ToDecimal(cellValue, CultureInfo.InvariantCulture);
                }
                
                calisan.ParaBirimiAnahtari = sayfa.Cells[satir, 13].Text;
                calisan.CalisanGrubu = sayfa.Cells[satir, 14].Text;
                calisan.BelgeTuruKodu = sayfa.Cells[satir, 15].Text;
                calisan.MasrafYeri = sayfa.Cells[satir, 16].Text;
                calisan.MasrafYeriAciklama = sayfa.Cells[satir, 17].Text;
                calisan.IstihdamKosullari = sayfa.Cells[satir, 18].Text;
                calisan.MeslekGrubuKodu = sayfa.Cells[satir, 19].Text;
                calisan.MeslekGrubuKoduAciklama = sayfa.Cells[satir, 20].Text;
                calisan.SSKRaporlariIcinKanunNo = sayfa.Cells[satir, 21].Text;
                calisan.AsgariUcretli = sayfa.Cells[satir, 22].Text;
                calisan.IBAN = sayfa.Cells[satir, 23].Text;
                calisan.BankaAnahtari = sayfa.Cells[satir, 24].Text;
                calisan.BankaHesapNumarasi = sayfa.Cells[satir, 25].Text;
                calisan.DE = sayfa.Cells[satir, 26].Text;

                _calisanlar.Add(calisan);
            }
        }
        
    }
}
