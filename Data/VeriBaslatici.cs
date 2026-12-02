using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Models;

namespace SutDefteri.Data;

public static class VeriBaslatici
{
    public static async Task KullanicilariEkleAsync(UygulamaDbContext db)
    {
        if (await db.Kullanicilar.AnyAsync())
        {
            return;
        }

        var yoneticiRol = await db.Roller.FirstAsync(r => r.RolAdi == "Yonetici");
        var personelRol = await db.Roller.FirstAsync(r => r.RolAdi == "Personel");
        var hasher = new PasswordHasher<Kullanici>();

        var yonetici = new Kullanici
        {
            KullaniciAdi = "admin",
            RolId = yoneticiRol.RolId
        };
        yonetici.SifreHash = hasher.HashPassword(yonetici, "123456");

        var personel = new Kullanici
        {
            KullaniciAdi = "personel",
            RolId = personelRol.RolId
        };
        personel.SifreHash = hasher.HashPassword(personel, "123456");

        db.Kullanicilar.AddRange(yonetici, personel);
        await db.SaveChangesAsync();
    }
}
