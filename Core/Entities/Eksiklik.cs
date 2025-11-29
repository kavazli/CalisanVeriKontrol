using System;

namespace CalisanVeriKontrol.Core.Entities;

public record Eksiklik(Calisan Calisan, List<string> EksikAlanlar);