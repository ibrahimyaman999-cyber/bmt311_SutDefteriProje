using System.ComponentModel.DataAnnotations;

namespace SutDefteri.Models;

public class AsiTuru
{
    public int AsiTurId { get; set; }

    [Display(Name = "Aşı adı")]
    public string AsiAdi { get; set; } = string.Empty;

    public ICollection<AsiKayit> AsiKayitlari { get; set; } = new List<AsiKayit>();
}
