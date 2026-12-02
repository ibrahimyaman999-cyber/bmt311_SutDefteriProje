using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SutDefteri.Data;
using SutDefteri.Models;
using SutDefteri.Models.ViewModels;

namespace SutDefteri.Controllers;

[Authorize(Roles = "Yonetici")]
public class KullanicilarController : Controller
{
    private readonly UygulamaDbContext _db;
    private readonly PasswordHasher<Kullanici> _hasher = new();

    public KullanicilarController(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Arama = q;
        var sorgu = _db.Kullanicilar.Include(k => k.Rol).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            sorgu = sorgu.Where(k => k.KullaniciAdi.Contains(q) || k.Rol!.RolAdi.Contains(q));
        }

        return View(await sorgu.OrderBy(k => k.KullaniciAdi).ToListAsync());
    }

    public IActionResult Create()
    {
        RolleriDoldur();
        return View(new KullaniciFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KullaniciFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
        {
            ModelState.AddModelError(nameof(model.Sifre), "Şifre zorunludur.");
        }

        if (!ModelState.IsValid)
        {
            RolleriDoldur(model.RolId);
            return View(model);
        }

        var kullanici = new Kullanici
        {
            KullaniciAdi = model.KullaniciAdi,
            RolId = model.RolId
        };
        kullanici.SifreHash = _hasher.HashPassword(kullanici, model.Sifre!);
        _db.Kullanicilar.Add(kullanici);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Kullanıcı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null) return NotFound();
        RolleriDoldur(kullanici.RolId);
        return View(new KullaniciFormViewModel
        {
            KullaniciId = kullanici.KullaniciId,
            KullaniciAdi = kullanici.KullaniciAdi,
            RolId = kullanici.RolId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KullaniciFormViewModel model)
    {
        if (id != model.KullaniciId) return BadRequest();
        if (!ModelState.IsValid)
        {
            RolleriDoldur(model.RolId);
            return View(model);
        }

        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null) return NotFound();

        kullanici.KullaniciAdi = model.KullaniciAdi;
        kullanici.RolId = model.RolId;
        if (!string.IsNullOrWhiteSpace(model.Sifre))
        {
            kullanici.SifreHash = _hasher.HashPassword(kullanici, model.Sifre);
        }

        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Kullanıcı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var kullanici = await _db.Kullanicilar.Include(k => k.Rol).FirstOrDefaultAsync(k => k.KullaniciId == id);
        if (kullanici == null) return NotFound();
        return View(kullanici);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null) return NotFound();
        _db.Kullanicilar.Remove(kullanici);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Kullanıcı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void RolleriDoldur(int? secili = null)
    {
        ViewBag.RolId = new SelectList(_db.Roller.OrderBy(r => r.RolAdi), "RolId", "RolAdi", secili);
    }
}
