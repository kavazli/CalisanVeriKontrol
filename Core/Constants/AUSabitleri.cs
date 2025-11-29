using System;

namespace CalisanVeriKontrol;

public static class AUSabitleri
{
    
    public static Decimal GunlukNet = 736.82m;
    public static Decimal GunlukNetEmekli = 792.08m;
    public static Decimal AylikNet = 22104.67m;
    public static Decimal AylikNetEmekli = 23762.40m;
    public static Decimal StajyerAylikUcret = 6631.40m;
    
   
    public static List<Decimal> AUListesi()
    {
        return new List<Decimal>
        {
            GunlukNet,
            GunlukNetEmekli,
            AylikNet,
            AylikNetEmekli       
        };
    }

}
