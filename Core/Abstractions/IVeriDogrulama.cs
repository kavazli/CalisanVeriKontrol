using System;
using System.Reflection;
using CalisanVeriKontrol.Core.Entities;


namespace CalisanVeriKontrol.Core.Abstractions;

public interface IVeriDogrulama
{   
    
    public List<Eksiklik> EksikAlanKontrol(List<Calisan> calisanlar, PropertyInfo[] props);
    public List<Eksiklik> IbanKontrol(List<Calisan> calisanlar);
    public List<Eksiklik> IbanHesapKontrol(List<Calisan> calisanlar);
    public List<Eksiklik> NormalEmekliKontrol(List<Calisan> calisanlar);
    public List<Eksiklik> AsgariUcretKontrol(List<Calisan> calisanlar);
    public List<Eksiklik> UcretKontrol(List<Calisan> calisanlar);
    public List<Eksiklik> Direkt_Indirek_Kontrol(List<Calisan> calisanlar);
    

}
