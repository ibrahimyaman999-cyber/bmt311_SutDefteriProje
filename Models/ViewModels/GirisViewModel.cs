using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models.ViewModels;

public class GirisViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı giriniz.")]
    [Display(Name = "Kullanıcı adı")]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre giriniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = string.Empty;
}
