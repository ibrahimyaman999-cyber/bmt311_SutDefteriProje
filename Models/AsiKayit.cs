using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class AsiKayit
{
    public int AsiKayitId { get; set; }

    [Required(ErrorMessage = "Hayvan seçiniz.")]
    [Display(Name = "Hayvan")]
    public int HayvanId { get; set; }

    [Required(ErrorMessage = "Aşı türü seçiniz.")]
    [Display(Name = "Aşı türü")]
    public int AsiTurId { get; set; }

    [Required]
    [Display(Name = "Aşı tarihi")]
    [DataType(DataType.Date)]
    public DateOnly AsiTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Sonraki aşı tarihi")]
    [DataType(DataType.Date)]
    public DateOnly? SonrakiAsiTarihi { get; set; }

    public Hayvan? Hayvan { get; set; }
    public AsiTuru? AsiTuru { get; set; }
}
