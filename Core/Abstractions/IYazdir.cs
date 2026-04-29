using System;
using CalisanVeriKontrol.Core.Entities;

namespace CalisanVeriKontrol.Core.Abstractions;

public interface IYazdir
{
   void TxtYaz(
                List<Eksiklik> eksik,
                List<Eksiklik> iban,
                List<Eksiklik> ibanHesap,
                List<Eksiklik> normalEmekli,
                List<Eksiklik> asgari,
                List<Eksiklik> ucret,
                List<Eksiklik> direktIndirek);
}
