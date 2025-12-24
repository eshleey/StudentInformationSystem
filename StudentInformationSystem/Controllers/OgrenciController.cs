using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class OgrenciController : Controller
{
    private readonly AppDbContext _context;

    public OgrenciController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Ogrenci
    public async Task<IActionResult> Index()
    {
        var list = await _context.Ogrenciler
            .Include(o => o.Bolum)
                .ThenInclude(b => b.Fakulte)
            .OrderBy(o => o.OgrenciID)
            .ToListAsync();

        return View(list);
    }

    // GET: /Ogrenci/Create
    public async Task<IActionResult> Create()
    {
        await FillBolumDropdown();
        return View();
    }

    // POST: /Ogrenci/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ogrenci ogrenci)
    {
        ogrenci.Ad = ogrenci.Ad?.Trim() ?? "";
        ogrenci.Soyad = ogrenci.Soyad?.Trim() ?? "";

        if (ogrenci.OgrenciID <= 0)
            ModelState.AddModelError(nameof(Ogrenci.OgrenciID), "Öğrenci numarası 0'dan büyük olmalı.");

        if (ogrenci.BolumID <= 0)
            ModelState.AddModelError(nameof(Ogrenci.BolumID), "Bölüm seçiniz.");

        if (!ModelState.IsValid)
        {
            await FillBolumDropdown(ogrenci.BolumID);
            return View(ogrenci);
        }

        // Aynı öğrenci no var mı?
        bool exists = await _context.Ogrenciler.AnyAsync(o => o.OgrenciID == ogrenci.OgrenciID);
        if (exists)
        {
            ModelState.AddModelError(nameof(Ogrenci.OgrenciID), "Bu öğrenci numarası zaten mevcut.");
            await FillBolumDropdown(ogrenci.BolumID);
            return View(ogrenci);
        }

        _context.Ogrenciler.Add(ogrenci);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: /Ogrenci/Edit/123
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var ogrenci = await _context.Ogrenciler.FindAsync(id);
        if (ogrenci is null) return NotFound();

        await FillBolumDropdown(ogrenci.BolumID);
        return View(ogrenci);
    }

    // POST: /Ogrenci/Edit/123
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ogrenci ogrenci)
    {
        if (id != ogrenci.OgrenciID) return NotFound();

        ogrenci.Ad = ogrenci.Ad?.Trim() ?? "";
        ogrenci.Soyad = ogrenci.Soyad?.Trim() ?? "";

        if (ogrenci.BolumID <= 0)
            ModelState.AddModelError(nameof(Ogrenci.BolumID), "Bölüm seçiniz.");

        if (!ModelState.IsValid)
        {
            await FillBolumDropdown(ogrenci.BolumID);
            return View(ogrenci);
        }

        _context.Update(ogrenci);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: /Ogrenci/Delete/123
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var ogrenci = await _context.Ogrenciler
            .Include(o => o.Bolum)
                .ThenInclude(b => b.Fakulte)
            .FirstOrDefaultAsync(o => o.OgrenciID == id);

        if (ogrenci is null) return NotFound();

        return View(ogrenci);
    }

    // POST: /Ogrenci/Delete/123
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ogrenci = await _context.Ogrenciler.FindAsync(id);
        if (ogrenci is null) return RedirectToAction(nameof(Index));

        // tOgrenciDers FK CASCADE ise otomatik silinir
        _context.Ogrenciler.Remove(ogrenci);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task FillBolumDropdown(int? selectedId = null)
    {
        var bolumler = await _context.Bolumler
            .Include(b => b.Fakulte)
            .OrderBy(b => b.Fakulte.FakulteAd)
            .ThenBy(b => b.BolumAd)
            .Select(b => new
            {
                b.BolumID,
                Text = b.Fakulte.FakulteAd + " - " + b.BolumAd
            })
            .ToListAsync();

        ViewBag.BolumID = new SelectList(bolumler, "BolumID", "Text", selectedId);
    }
}
