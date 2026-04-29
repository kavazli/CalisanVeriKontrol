using System;

namespace CalisanVeriKontrol;

public static class AUSabitleri
{
    
    public static Decimal GunlukNet = 935.85m;
    public static Decimal GunlukNetEmekli = 1006.04m;
    public static Decimal AylikNet = 28075.50m;
    public static Decimal AylikNetEmekli = 30181.20m;
    public static Decimal StajyerAylikUcret = 8423m;
    
   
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
