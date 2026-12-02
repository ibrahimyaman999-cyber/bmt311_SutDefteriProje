using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models.ViewModels;

public class KullaniciFormViewModel
{
    public int? KullaniciId { get; set; }

    [Required]
    [Display(Name = "Kullanıcı adı")]
    [StringLength(50)]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Display(Name = "Şifre")]
    [DataType(DataType.Password)]
    public string? Sifre { get; set; }

    [Required]
    [Display(Name = "Rol")]
    public int RolId { get; set; }
}
