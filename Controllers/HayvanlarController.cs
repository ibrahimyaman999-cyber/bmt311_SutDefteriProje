using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using SutDefteri.Data;
using SutDefteri.Models;

namespace SutDefteri.Controllers;

[Authorize]
public class HayvanlarController : Controller
{
    private readonly UygulamaDbContext _db;

    public HayvanlarController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Arama = q;
        var liste = await _db.Hayvanlar
            .FromSqlRaw("SELECT * FROM sp_hayvan_ara({0})", q ?? string.Empty)
            .OrderBy(h => h.KupeNo)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> Details(int id)
    {
        var hayvan = await _db.Hayvanlar
            .Include(h => h.SutKayitlari)
            .Include(h => h.AsiKayitlari).ThenInclude(a => a.AsiTuru)
            .FirstOrDefaultAsync(h => h.HayvanId == id);
        if (hayvan == null) return NotFound();
        return View(hayvan);
    }

    public IActionResult Create()
    {
        return View(new Hayvan());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hayvan model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _db.Database.ExecuteSqlRawAsync(
                "CALL sp_hayvan_ekle(@kupe, @ad, @cins, @dogum)",
                new NpgsqlParameter("kupe", NpgsqlDbType.Varchar) { Value = model.KupeNo },
                new NpgsqlParameter("ad", NpgsqlDbType.Varchar) { Value = model.HayvanAdi ?? (object)DBNull.Value },
                new NpgsqlParameter("cins", NpgsqlDbType.Varchar) { Value = model.Cins ?? (object)DBNull.Value },
                new NpgsqlParameter("dogum", NpgsqlDbType.Date) { Value = model.DogumTarihi ?? (object)DBNull.Value });
            TempData["Mesaj"] = "Hayvan kaydı eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, HataMetni(ex));
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hayvan = await _db.Hayvanlar.FindAsync(id);
        if (hayvan == null) return NotFound();
        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Hayvan model)
    {
        if (id != model.HayvanId) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        try
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Hayvan kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, HataMetni(ex));
            return View(model);
        }
    }

    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        var hayvan = await _db.Hayvanlar.FindAsync(id);
        if (hayvan == null) return NotFound();
        return View(hayvan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hayvan = await _db.Hayvanlar.FindAsync(id);
        if (hayvan == null) return NotFound();

        try
        {
            _db.Hayvanlar.Remove(hayvan);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Hayvan kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Hata"] = "Silinemedi. Hayvana bağlı süt veya aşı kaydı olabilir. " + HataMetni(ex);
            return RedirectToAction(nameof(Index));
        }
    }

    private static string HataMetni(Exception ex)
    {
        var metin = ex.InnerException?.Message ?? ex.Message;
        if (metin.Contains("hayvanlar_kupe_no_key"))
            return "Bu küpe numarası zaten kayıtlı.";
        return metin;
    }
}
