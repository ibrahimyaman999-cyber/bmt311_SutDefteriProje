using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;
using SutDefteri.Models;

namespace SutDefteri.Controllers;

[Authorize]
public class SutKayitlariController : Controller
{
    private readonly UygulamaDbContext _db;

    public SutKayitlariController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Arama = q;
        var sorgu = _db.SutKayitlari.Include(s => s.Hayvan).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            sorgu = sorgu.Where(s =>
                s.Hayvan!.KupeNo.Contains(q) ||
                (s.Hayvan.HayvanAdi != null && s.Hayvan.HayvanAdi.Contains(q)));
        }

        var liste = await sorgu.OrderByDescending(s => s.Tarih).ThenBy(s => s.Hayvan!.KupeNo).ToListAsync();
        return View(liste);
    }

    public IActionResult Create()
    {
        HayvanlariDoldur();
        return View(new SutKayit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SutKayit model)
    {
        if (!ModelState.IsValid)
        {
            HayvanlariDoldur(model.HayvanId);
            return View(model);
        }

        try
        {
            _db.SutKayitlari.Add(model);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Süt kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, HataMetni(ex));
            HayvanlariDoldur(model.HayvanId);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kayit = await _db.SutKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        HayvanlariDoldur(kayit.HayvanId);
        return View(kayit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SutKayit model)
    {
        if (id != model.SutKayitId) return BadRequest();
        if (!ModelState.IsValid)
        {
            HayvanlariDoldur(model.HayvanId);
            return View(model);
        }

        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Süt kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, HataMetni(ex));
            HayvanlariDoldur(model.HayvanId);
            return View(model);
        }
    }

    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        var kayit = await _db.SutKayitlari.Include(s => s.Hayvan).FirstOrDefaultAsync(s => s.SutKayitId == id);
        if (kayit == null) return NotFound();
        return View(kayit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kayit = await _db.SutKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        _db.SutKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Süt kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void HayvanlariDoldur(int? secili = null)
    {
        ViewBag.HayvanId = new SelectList(
            _db.Hayvanlar.OrderBy(h => h.KupeNo).ToList(),
            "HayvanId",
            "KupeNo",
            secili);
    }

    private static string HataMetni(Exception ex)
    {
        var metin = ex.InnerException?.Message ?? ex.Message;
        if (metin.Contains("uq_sut_hayvan_tarih"))
            return "Bu hayvan için seçilen tarihte zaten süt kaydı var.";
        if (metin.Contains("Ileri tarihli"))
            return "İleri tarihli süt kaydı girilemez (trigger).";
        if (metin.Contains("80 litre"))
            return "Bir hayvan için günlük süt miktarı 80 litreyi geçemez (trigger).";
        return metin;
    }
}
