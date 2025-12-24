using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class FakulteController : Controller
{
    private readonly AppDbContext _context;

    public FakulteController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Fakulte
    public async Task<IActionResult> Index()
    {
        var list = await _context.Fakulteler
            .OrderBy(f => f.FakulteAd)
            .ToListAsync();

        return View(list);
    }

    // GET: /Fakulte/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Fakulte/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FakulteAd")] Fakulte fakulte)
    {
        fakulte.FakulteAd = fakulte.FakulteAd?.Trim() ?? "";

        if (!ModelState.IsValid)
            return View(fakulte);

        try
        {
            _context.Fakulteler.Add(fakulte);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Bu fakülte adı zaten mevcut.");
            return View(fakulte);
        }
    }

    // GET: /Fakulte/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var fakulte = await _context.Fakulteler.FindAsync(id);
        if (fakulte is null) return NotFound();

        return View(fakulte);
    }

    // POST: /Fakulte/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("FakulteID,FakulteAd")] Fakulte fakulte)
    {
        if (id != fakulte.FakulteID) return NotFound();

        fakulte.FakulteAd = fakulte.FakulteAd?.Trim() ?? "";

        if (!ModelState.IsValid)
            return View(fakulte);

        try
        {
            _context.Update(fakulte);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Bu fakülte adı zaten mevcut.");
            return View(fakulte);
        }
    }

    // GET: /Fakulte/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var fakulte = await _context.Fakulteler.FirstOrDefaultAsync(f => f.FakulteID == id);
        if (fakulte is null) return NotFound();

        return View(fakulte);
    }

    // POST: /Fakulte/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var fakulte = await _context.Fakulteler.FindAsync(id);
        if (fakulte is null) return RedirectToAction(nameof(Index));

        // NO ACTION: Fakülte altında bölüm varsa DB silmeye izin vermez.
        // Bu yüzden önce kontrol edelim:
        bool hasBolum = await _context.Bolumler.AnyAsync(b => b.FakulteID == id);
        if (hasBolum)
        {
            TempData["Error"] = "Bu fakülteye bağlı bölüm(ler) var. Önce bölümleri silin veya başka fakülteye taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        _context.Fakulteler.Remove(fakulte);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
