using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;
using SutDefteri.Models.ViewModels;

namespace SutDefteri.Controllers;

[Authorize]
public class RaporlarController : Controller
{
    private readonly UygulamaDbContext _db;

    public RaporlarController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> GunlukSut(DateOnly? tarih)
    {
        var secilen = tarih ?? DateOnly.FromDateTime(DateTime.Today);
        ViewBag.Tarih = secilen;
        var liste = await _db.Database
            .SqlQueryRaw<GunlukSutSatir>("SELECT * FROM sp_gunluk_sut_raporu({0})", secilen)
            .ToListAsync();
        ViewBag.Toplam = liste.Sum(x => x.litre);
        return View(liste);
    }

    public async Task<IActionResult> AylikSut(int? yil, int? ay)
    {
        var bugun = DateTime.Today;
        var secYil = yil ?? bugun.Year;
        var secAy = ay ?? bugun.Month;
        ViewBag.Yil = secYil;
        ViewBag.Ay = secAy;
        var liste = await _db.Database
            .SqlQueryRaw<AylikSutSatir>("SELECT * FROM sp_aylik_sut_raporu({0}, {1})", secYil, secAy)
            .ToListAsync();
        ViewBag.Toplam = liste.Sum(x => x.toplam_litre);
        return View(liste);
    }

    public async Task<IActionResult> GelirGider(DateOnly? baslangic, DateOnly? bitis)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var b = baslangic ?? new DateOnly(bugun.Year, bugun.Month, 1);
        var s = bitis ?? bugun;
        ViewBag.Baslangic = b;
        ViewBag.Bitis = s;
        var liste = await _db.Database
            .SqlQueryRaw<GelirGiderRaporSatir>("SELECT * FROM sp_gelir_gider_raporu({0}, {1})", b, s)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> KarZarar(DateOnly? baslangic, DateOnly? bitis)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var b = baslangic ?? new DateOnly(bugun.Year, bugun.Month, 1);
        var s = bitis ?? bugun;
        ViewBag.Baslangic = b;
        ViewBag.Bitis = s;
        var sonuc = await _db.Database
            .SqlQueryRaw<KarZararSatir>("SELECT * FROM sp_kar_zarar_raporu({0}, {1})", b, s)
            .FirstOrDefaultAsync();
        return View(sonuc ?? new KarZararSatir());
    }
}
