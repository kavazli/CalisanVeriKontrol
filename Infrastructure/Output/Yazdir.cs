using System;
using CalisanVeriKontrol.Core.Abstractions;
using CalisanVeriKontrol.Core.Entities;

namespace CalisanVeriKontrol;

public class Yazdir : IYazdir
{
    public void TxtYaz(
                       List<Eksiklik> eksik,
                       List<Eksiklik> iban,
                       List<Eksiklik> ibanHesap,
                       List<Eksiklik> normalEmekli,
                       List<Eksiklik> asgari,
                       List<Eksiklik> ucret,
                       List<Eksiklik> direktIndirek
                       )
    {
        using var w = new StreamWriter("EksikAlanlar.txt");
        w.WriteLine("Eksik Alanlar:");
        foreach (var e in eksik)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Eksik IBAN Bilgileri:");
        foreach (var e in iban)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Eksik IBAN Hesap Bilgileri:");
        foreach (var e in ibanHesap)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Asgari Ücret Kontrolü:");
        foreach (var e in asgari)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Normal Emekli Kontrolü:");
        foreach (var e in normalEmekli)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Ücret Türü Kontrolü:");
        foreach (var e in ucret)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
        w.WriteLine();
        w.WriteLine("Direkt/İndirekt Kontrolü:");
        foreach (var e in direktIndirek)
            w.WriteLine($"Çalışan: {e.Calisan.PersonelNumarasi} {e.Calisan.PersonelAltAlani} | {string.Join(", ", e.EksikAlanlar)}");
    }
}