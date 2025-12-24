using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class OgrenciDersController : Controller
{
    private readonly AppDbContext _context;

    public OgrenciDersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /OgrenciDers
    public async Task<IActionResult> Index()
    {
        await FillOgrenciDropdown();
        return View();
    }

    // POST: /OgrenciDers/Load
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Load(int ogrenciId, short yil, byte yariyil)
    {
        if (ogrenciId <= 0) ModelState.AddModelError("", "Öğrenci seçiniz.");
        if (yil < 2000 || yil > 2100) ModelState.AddModelError("", "Yıl 2000-2100 aralığında olmalı.");
        if (yariyil is not (1 or 2)) ModelState.AddModelError("", "Yarıyıl 1 veya 2 olmalı.");

        if (!ModelState.IsValid)
        {
            await FillOgrenciDropdown(ogrenciId);
            return View("Index");
        }

        return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });
    }

    // GET: /OgrenciDers/Manage?ogrenciId=1&yil=2025&yariyil=1
    public async Task<IActionResult> Manage(int ogrenciId, short yil, byte yariyil)
    {
        var ogrenci = await _context.Ogrenciler
            .Include(o => o.Bolum)
                .ThenInclude(b => b.Fakulte)
            .FirstOrDefaultAsync(o => o.OgrenciID == ogrenciId);

        if (ogrenci is null) return NotFound();

        var kayitlar = await _context.OgrenciDersler
            .Where(od => od.OgrenciID == ogrenciId && od.Yil == yil && od.Yariyil == yariyil)
            .Include(od => od.Ders)
                .ThenInclude(d => d.Bolum)
            .OrderBy(od => od.Ders.DersAd)
            .ToListAsync();

        // Öğrencinin bölümüne ait dersler (atanmamış olanlar)
        var atanmisDersIdler = kayitlar.Select(k => k.DersID).ToHashSet();

        var uygunDersler = await _context.Dersler
            .Where(d => d.BolumID == ogrenci.BolumID)
            .OrderBy(d => d.DersAd)
            .ToListAsync();

        ViewBag.DersList = new SelectList(
            uygunDersler.Where(d => !atanmisDersIdler.Contains(d.DersID)),
            "DersID",
            "DersAd"
        );

        ViewBag.Ogrenci = ogrenci;
        ViewBag.Yil = yil;
        ViewBag.Yariyil = yariyil;

        return View(kayitlar);
    }

    // POST: /OgrenciDers/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int ogrenciId, short yil, byte yariyil, int dersId)
    {
        if (dersId <= 0)
            return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });

        // aynı kayıt var mı?
        bool exists = await _context.OgrenciDersler.AnyAsync(od =>
            od.OgrenciID == ogrenciId && od.DersID == dersId && od.Yil == yil && od.Yariyil == yariyil);

        if (!exists)
        {
            _context.OgrenciDersler.Add(new OgrenciDers
            {
                OgrenciID = ogrenciId,
                DersID = dersId,
                Yil = yil,
                Yariyil = yariyil
            });

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });
    }

    // POST: /OgrenciDers/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int ogrenciId, short yil, byte yariyil, int dersId)
    {
        var kayit = await _context.OgrenciDersler.FindAsync(ogrenciId, dersId, yil, yariyil);
        if (kayit != null)
        {
            _context.OgrenciDersler.Remove(kayit);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });
    }

    // POST: /OgrenciDers/Change
    // Eski dersi silip yeni dersi ekler (aynı yıl-yarıyıl içinde)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Change(int ogrenciId, short yil, byte yariyil, int oldDersId, int newDersId)
    {
        if (newDersId <= 0)
            return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });

        var oldKayit = await _context.OgrenciDersler.FindAsync(ogrenciId, oldDersId, yil, yariyil);
        if (oldKayit != null)
            _context.OgrenciDersler.Remove(oldKayit);

        bool existsNew = await _context.OgrenciDersler.AnyAsync(od =>
            od.OgrenciID == ogrenciId && od.DersID == newDersId && od.Yil == yil && od.Yariyil == yariyil);

        if (!existsNew)
        {
            _context.OgrenciDersler.Add(new OgrenciDers
            {
                OgrenciID = ogrenciId,
                DersID = newDersId,
                Yil = yil,
                Yariyil = yariyil
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Manage), new { ogrenciId, yil, yariyil });
    }

    private async Task FillOgrenciDropdown(int? selectedId = null)
    {
        var ogrenciler = await _context.Ogrenciler
            .OrderBy(o => o.OgrenciID)
            .Select(o => new
            {
                o.OgrenciID,
                Text = o.OgrenciID + " - " + o.Ad + " " + o.Soyad
            })
            .ToListAsync();

        ViewBag.OgrenciId = new SelectList(ogrenciler, "OgrenciID", "Text", selectedId);
    }
}
