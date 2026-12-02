using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class SutKayit
{
    public int SutKayitId { get; set; }

    [Required(ErrorMessage = "Hayvan seçiniz.")]
    [Display(Name = "Hayvan")]
    public int HayvanId { get; set; }

    [Required]
    [Display(Name = "Tarih")]
    [DataType(DataType.Date)]
    public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Litre giriniz.")]
    [Display(Name = "Litre")]
    [Range(0.01, 80, ErrorMessage = "Litre 0 ile 80 arasında olmalıdır.")]
    public decimal Litre { get; set; }

    public Hayvan? Hayvan { get; set; }
}
