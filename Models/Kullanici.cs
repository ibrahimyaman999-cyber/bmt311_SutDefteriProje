using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class Kullanici
{
    public int KullaniciId { get; set; }

    [Display(Name = "Rol")]
    public int RolId { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [Display(Name = "Kullanıcı adı")]
    [StringLength(50)]
    public string KullaniciAdi { get; set; } = string.Empty;

    public string SifreHash { get; set; } = string.Empty;

    public Rol? Rol { get; set; }
}
