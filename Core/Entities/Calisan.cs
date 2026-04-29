using System;

namespace CalisanVeriKontrol;

public class Calisan
{
    public string? PersonelNumarasi { get; set; }
    public string? AdiSoyadi { get; set; }
    public string? SgkNo { get; set; }
    public string? TCKimlikNumarasi { get; set; }
    public string? IseGirisTarihi { get; set; }
    public string? IstenAyrilmaTarihi { get; set; }
    public string? PersonelAltAlani { get; set; }
    public string? OrganizasyonBirimi { get; set; }
    public string? Pozisyon { get; set; }
    public string? CalisanAltGrubu { get; set; }
    public string? UcretTuru { get; set; }
    public Decimal? OdemelerIcinUcretTuruTutari { get; set; }
    public string? ParaBirimiAnahtari { get; set; }
    public string? CalisanGrubu { get; set; }
    public string? BelgeTuruKodu { get; set; }
    public string? MasrafYeri { get; set; }
    public string? MasrafYeriAciklama { get; set; }
    public string? IstihdamKosullari { get; set; }
    public string? MeslekGrubuKodu { get; set; }
    public string? MeslekGrubuKoduAciklama { get; set; }
    public string? SSKRaporlariIcinKanunNo { get; set; }
    public string? AsgariUcretli { get; set; }
    public string? IBAN { get; set; }
    public string? BankaAnahtari { get; set; }
    public string? BankaHesapNumarasi { get; set; }
    public string? DE { get; set; }



    public override string ToString()
    {
        return $"Personel No: {PersonelNumarasi}\n" +
               $"Adı Soyadı: {AdiSoyadi}\n" +
               $"TC Kimlik No: {TCKimlikNumarasi}\n" +
               $"İşe Giriş Tarihi: {IseGirisTarihi}\n" +
               $"İşten Ayrılma Tarihi: {IstenAyrilmaTarihi}\n" +
               $"Pozisyon: {Pozisyon}\n" +
               $"Ücret Tutarı: {OdemelerIcinUcretTuruTutari}";
    }
}