using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class Rol
{
    public int RolId { get; set; }

    [Display(Name = "Rol")]
    public string RolAdi { get; set; } = string.Empty;

    public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
}
