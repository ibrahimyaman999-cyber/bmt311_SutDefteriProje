using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class GelirGiderKayit
{
    public int KayitId { get; set; }

    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    [Required]
    [Display(Name = "Tarih")]
    [DataType(DataType.Date)]
    public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required]
    [Display(Name = "Tutar")]
    [Range(0.01, 999999999, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
    public decimal Tutar { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(255)]
    public string? Aciklama { get; set; }

    public GelirGiderKategori? Kategori { get; set; }
}
