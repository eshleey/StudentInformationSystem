using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers
{
    public class DersController : Controller
    {
        private readonly AppDbContext _context;

        public DersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Ders
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Bolum)
                    .ThenInclude(b => b.Fakulte)
                .OrderBy(d => d.DersAd)
                .ToListAsync();

            return View(dersler);
        }

        // GET: /Ders/Create
        public async Task<IActionResult> Create()
        {
            await FillBolumDropdown();
            return View();
        }

        // POST: /Ders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ders ders)
        {
            ders.DersAd = ders.DersAd?.Trim() ?? "";

            if (ders.BolumID <= 0)
                ModelState.AddModelError(nameof(Ders.BolumID), "Bölüm seçiniz.");

            if (!ModelState.IsValid)
            {
                await FillBolumDropdown(ders.BolumID);
                return View(ders);
            }

            try
            {
                _context.Dersler.Add(ders);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                // Unique constraint patlarsa (dersAd) veya (bolumID, dersAd) durumuna göre
                ModelState.AddModelError("", "Bu bölümde aynı isimde ders zaten mevcut.");
                await FillBolumDropdown(ders.BolumID);
                return View(ders);
            }
        }

        // GET: /Ders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();

            var ders = await _context.Dersler.FindAsync(id);
            if (ders is null) return NotFound();

            await FillBolumDropdown(ders.BolumID);
            return View(ders);
        }

        // POST: /Ders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ders ders)
        {
            if (id != ders.DersID) return NotFound();

            ders.DersAd = ders.DersAd?.Trim() ?? "";

            if (ders.BolumID <= 0)
                ModelState.AddModelError(nameof(Ders.BolumID), "Bölüm seçiniz.");

            if (!ModelState.IsValid)
            {
                await FillBolumDropdown(ders.BolumID);
                return View(ders);
            }

            try
            {
                _context.Update(ders);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Dersler.AnyAsync(d => d.DersID == id))
                    return NotFound();

                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Bu bölümde aynı isimde ders zaten mevcut.");
                await FillBolumDropdown(ders.BolumID);
                return View(ders);
            }
        }

        // GET: /Ders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var ders = await _context.Dersler
                .Include(d => d.Bolum)
                    .ThenInclude(b => b.Fakulte)
                .FirstOrDefaultAsync(d => d.DersID == id);

            if (ders is null) return NotFound();

            return View(ders);
        }

        // POST: /Ders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders is null) return RedirectToAction(nameof(Index));

            // tOgrenciDers -> tDers ON DELETE CASCADE ise bağlı kayıtlar otomatik silinir.
            _context.Dersler.Remove(ders);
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
}
