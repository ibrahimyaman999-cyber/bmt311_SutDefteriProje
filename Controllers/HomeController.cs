using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;

namespace SutDefteri.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly UygulamaDbContext _db;

    public HomeController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var ayBaslangic = new DateOnly(bugun.Year, bugun.Month, 1);

        ViewBag.HayvanSayisi = await _db.Hayvanlar.CountAsync();
        ViewBag.BugunSut = await _db.SutKayitlari
            .Where(s => s.Tarih == bugun)
            .SumAsync(s => (decimal?)s.Litre) ?? 0;
        ViewBag.AyGelir = await _db.GelirGiderKayitlari
            .Where(g => g.Tarih >= ayBaslangic && g.Kategori!.IslemTuru == "Gelir")
            .SumAsync(g => (decimal?)g.Tutar) ?? 0;
        ViewBag.AyGider = await _db.GelirGiderKayitlari
            .Where(g => g.Tarih >= ayBaslangic && g.Kategori!.IslemTuru == "Gider")
            .SumAsync(g => (decimal?)g.Tutar) ?? 0;
        ViewBag.YaklasanAsilar = await _db.AsiKayitlari
            .Include(a => a.Hayvan)
            .Include(a => a.AsiTuru)
            .Where(a => a.SonrakiAsiTarihi != null && a.SonrakiAsiTarihi <= bugun.AddDays(14))
            .OrderBy(a => a.SonrakiAsiTarihi)
            .Take(8)
            .ToListAsync();

        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
