namespace SutDefteri.Models.ViewModels;

public class GunlukSutSatir
{
    public int hayvan_id { get; set; }
    public string kupe_no { get; set; } = string.Empty;
    public string? hayvan_adi { get; set; }
    public decimal litre { get; set; }
}

public class AylikSutSatir
{
    public DateOnly gun { get; set; }
    public decimal toplam_litre { get; set; }
    public long kayit_sayisi { get; set; }
}

public class GelirGiderRaporSatir
{
    public string islem_turu { get; set; } = string.Empty;
    public string kategori_adi { get; set; } = string.Empty;
    public decimal toplam { get; set; }
}

public class KarZararSatir
{
    public decimal toplam_gelir { get; set; }
    public decimal toplam_gider { get; set; }
    public decimal kar_zarar { get; set; }
}

public class HayvanAramaSatir
{
    public int hayvan_id { get; set; }
    public string kupe_no { get; set; } = string.Empty;
    public string? hayvan_adi { get; set; }
    public string? cins { get; set; }
    public DateOnly? dogum_tarihi { get; set; }
}
