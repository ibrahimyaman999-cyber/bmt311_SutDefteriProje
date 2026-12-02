using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;
using SutDefteri.Models;

namespace SutDefteri.Controllers;

[Authorize]
public class GelirGiderController : Controller
{
    private readonly UygulamaDbContext _db;

    public GelirGiderController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Arama = q;
        var sorgu = _db.GelirGiderKayitlari.Include(g => g.Kategori).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            sorgu = sorgu.Where(g =>
                g.Kategori!.KategoriAdi.Contains(q) ||
                g.Kategori.IslemTuru.Contains(q) ||
                (g.Aciklama != null && g.Aciklama.Contains(q)));
        }

        return View(await sorgu.OrderByDescending(g => g.Tarih).ToListAsync());
    }

    public IActionResult Create()
    {
        KategorileriDoldur();
        return View(new GelirGiderKayit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GelirGiderKayit model)
    {
        if (!ModelState.IsValid)
        {
            KategorileriDoldur(model.KategoriId);
            return View(model);
        }

        _db.GelirGiderKayitlari.Add(model);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Gelir-gider kaydı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kayit = await _db.GelirGiderKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        KategorileriDoldur(kayit.KategoriId);
        return View(kayit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GelirGiderKayit model)
    {
        if (id != model.KayitId) return BadRequest();
        if (!ModelState.IsValid)
        {
            KategorileriDoldur(model.KategoriId);
            return View(model);
        }

        _db.Update(model);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Gelir-gider kaydı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        var kayit = await _db.GelirGiderKayitlari.Include(g => g.Kategori)
            .FirstOrDefaultAsync(g => g.KayitId == id);
        if (kayit == null) return NotFound();
        return View(kayit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kayit = await _db.GelirGiderKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        _db.GelirGiderKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Gelir-gider kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void KategorileriDoldur(int? secili = null)
    {
        var liste = _db.GelirGiderKategorileri
            .OrderBy(k => k.IslemTuru)
            .ThenBy(k => k.KategoriAdi)
            .Select(k => new { k.KategoriId, Ad = k.IslemTuru + " - " + k.KategoriAdi })
            .ToList();
        ViewBag.KategoriId = new SelectList(liste, "KategoriId", "Ad", secili);
    }
}
