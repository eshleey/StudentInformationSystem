using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class BolumController : Controller
{
    private readonly AppDbContext _context;

    public BolumController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Bolum
    public async Task<IActionResult> Index()
    {
        var list = await _context.Bolumler
            .Include(b => b.Fakulte)
            .OrderBy(b => b.Fakulte.FakulteAd)
            .ThenBy(b => b.BolumAd)
            .ToListAsync();

        return View(list);
    }

    // GET: /Bolum/Create
    public async Task<IActionResult> Create()
    {
        await FillFakulteDropdown();
        return View();
    }

    // POST: /Bolum/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BolumAd,FakulteID")] Bolum bolum)
    {
        bolum.BolumAd = bolum.BolumAd?.Trim() ?? "";

        if (!ModelState.IsValid)
        {
            await FillFakulteDropdown(bolum.FakulteID);
            return View(bolum);
        }

        try
        {
            _context.Bolumler.Add(bolum);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            // Unique (fakulteID, bolumAd) patlarsa
            ModelState.AddModelError("", "Bu fakültede aynı isimde bölüm zaten mevcut.");
            await FillFakulteDropdown(bolum.FakulteID);
            return View(bolum);
        }
    }

    // GET: /Bolum/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var bolum = await _context.Bolumler.FindAsync(id);
        if (bolum is null) return NotFound();

        await FillFakulteDropdown(bolum.FakulteID);
        return View(bolum);
    }

    // POST: /Bolum/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("BolumID,BolumAd,FakulteID")] Bolum bolum)
    {
        if (id != bolum.BolumID) return NotFound();

        bolum.BolumAd = bolum.BolumAd?.Trim() ?? "";

        if (!ModelState.IsValid)
        {
            await FillFakulteDropdown(bolum.FakulteID);
            return View(bolum);
        }

        try
        {
            _context.Update(bolum);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Bu fakültede aynı isimde bölüm zaten mevcut.");
            await FillFakulteDropdown(bolum.FakulteID);
            return View(bolum);
        }
    }

    // GET: /Bolum/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var bolum = await _context.Bolumler
            .Include(b => b.Fakulte)
            .FirstOrDefaultAsync(b => b.BolumID == id);

        if (bolum is null) return NotFound();

        return View(bolum);
    }

    // POST: /Bolum/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var bolum = await _context.Bolumler.FindAsync(id);
        if (bolum is null) return RedirectToAction(nameof(Index));

        // Bölüm altında öğrenci varsa NO ACTION olduğu için silinemez.
        bool hasOgrenci = await _context.Ogrenciler.AnyAsync(o => o.BolumID == id);
        if (hasOgrenci)
        {
            TempData["Error"] = "Bu bölüme bağlı öğrenci(ler) var. Önce öğrencileri silin veya başka bölüme taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        _context.Bolumler.Remove(bolum);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task FillFakulteDropdown(int? selectedId = null)
    {
        var fakulteler = await _context.Fakulteler
            .OrderBy(f => f.FakulteAd)
            .ToListAsync();

        ViewBag.FakulteID = new SelectList(fakulteler, "FakulteID", "FakulteAd", selectedId);
    }
}
