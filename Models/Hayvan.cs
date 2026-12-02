using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class Hayvan
{
    public int HayvanId { get; set; }

    [Required(ErrorMessage = "Küpe no zorunludur.")]
    [Display(Name = "Küpe no")]
    [StringLength(20)]
    public string KupeNo { get; set; } = string.Empty;

    [Display(Name = "Hayvan adı")]
    [StringLength(50)]
    public string? HayvanAdi { get; set; }

    [Display(Name = "Cins")]
    [StringLength(50)]
    public string? Cins { get; set; }

    [Display(Name = "Doğum tarihi")]
    [DataType(DataType.Date)]
    public DateOnly? DogumTarihi { get; set; }

    public ICollection<SutKayit> SutKayitlari { get; set; } = new List<SutKayit>();
    public ICollection<AsiKayit> AsiKayitlari { get; set; } = new List<AsiKayit>();
}
