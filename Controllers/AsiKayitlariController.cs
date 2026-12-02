using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;
using SutDefteri.Models;

namespace SutDefteri.Controllers;

[Authorize]
public class AsiKayitlariController : Controller
{
    private readonly UygulamaDbContext _db;

    public AsiKayitlariController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Arama = q;
        var sorgu = _db.AsiKayitlari
            .Include(a => a.Hayvan)
            .Include(a => a.AsiTuru)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            sorgu = sorgu.Where(a =>
                a.Hayvan!.KupeNo.Contains(q) ||
                (a.Hayvan.HayvanAdi != null && a.Hayvan.HayvanAdi.Contains(q)) ||
                a.AsiTuru!.AsiAdi.Contains(q));
        }

        return View(await sorgu.OrderByDescending(a => a.AsiTarihi).ToListAsync());
    }

    public IActionResult Create()
    {
        ListeleriDoldur();
        return View(new AsiKayit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AsiKayit model)
    {
        if (!ModelState.IsValid)
        {
            ListeleriDoldur(model.HayvanId, model.AsiTurId);
            return View(model);
        }

        try
        {
            _db.AsiKayitlari.Add(model);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Aşı kaydı eklendi. Sonraki aşı tarihi boşsa trigger 6 ay ekler.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
            ListeleriDoldur(model.HayvanId, model.AsiTurId);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kayit = await _db.AsiKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        ListeleriDoldur(kayit.HayvanId, kayit.AsiTurId);
        return View(kayit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AsiKayit model)
    {
        if (id != model.AsiKayitId) return BadRequest();
        if (!ModelState.IsValid)
        {
            ListeleriDoldur(model.HayvanId, model.AsiTurId);
            return View(model);
        }

        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
            ListeleriDoldur(model.HayvanId, model.AsiTurId);
            return View(model);
        }
    }

    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        var kayit = await _db.AsiKayitlari
            .Include(a => a.Hayvan)
            .Include(a => a.AsiTuru)
            .FirstOrDefaultAsync(a => a.AsiKayitId == id);
        if (kayit == null) return NotFound();
        return View(kayit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kayit = await _db.AsiKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        _db.AsiKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void ListeleriDoldur(int? hayvanId = null, int? asiTurId = null)
    {
        ViewBag.HayvanId = new SelectList(_db.Hayvanlar.OrderBy(h => h.KupeNo), "HayvanId", "KupeNo", hayvanId);
        ViewBag.AsiTurId = new SelectList(_db.AsiTurleri.OrderBy(t => t.AsiAdi), "AsiTurId", "AsiAdi", asiTurId);
    }
}
