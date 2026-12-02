using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class GelirGiderKategori
{
    public int KategoriId { get; set; }

    [Display(Name = "Kategori")]
    public string KategoriAdi { get; set; } = string.Empty;

    [Display(Name = "İşlem türü")]
    public string IslemTuru { get; set; } = string.Empty;

    public ICollection<GelirGiderKayit> Kayitlar { get; set; } = new List<GelirGiderKayit>();
}
