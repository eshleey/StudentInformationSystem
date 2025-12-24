using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.ViewModels;

namespace StudentInformationSystem.Controllers;

public class NotlarController : Controller
{
    private readonly AppDbContext _context;

    public NotlarController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Notlar
    public async Task<IActionResult> Index()
    {
        await FillDersDropdown();
        ViewBag.DefaultYil = (short)DateTime.Now.Year;
        ViewBag.DefaultYariyil = (byte)1;
        return View();
    }

    // POST: /Notlar/Go
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Go(int dersId, short yil, byte yariyil)
    {
        if (dersId <= 0) return RedirectToAction(nameof(Index));
        return RedirectToAction(nameof(Manage), new { dersId, yil, yariyil });
    }

    // GET: /Notlar/Manage?dersId=1&yil=2025&yariyil=1
    public async Task<IActionResult> Manage(int dersId, short yil, byte yariyil)
    {
        if (dersId <= 0) return RedirectToAction(nameof(Index));

        // Ders + bölüm + fakülte bilgisi
        var dersInfo = await _context.Dersler
            .Include(d => d.Bolum)
                .ThenInclude(b => b.Fakulte)
            .Where(d => d.DersID == dersId)
            .Select(d => new
            {
                d.DersID,
                d.DersAd,
                FakulteAd = d.Bolum.Fakulte.FakulteAd,
                BolumAd = d.Bolum.BolumAd
            })
            .FirstOrDefaultAsync();

        if (dersInfo is null) return NotFound();

        var vm = new NotGirisVM
        {
            DersID = dersInfo.DersID,
            DersAd = dersInfo.DersAd,
            FakulteAd = dersInfo.FakulteAd,
            BolumAd = dersInfo.BolumAd,
            Yil = yil,
            Yariyil = yariyil
        };

        vm.Rows = await _context.OgrenciDersler
            .Where(od => od.DersID == dersId && od.Yil == yil && od.Yariyil == yariyil)
            .Include(od => od.Ogrenci)
                .ThenInclude(o => o.Bolum)
                    .ThenInclude(b => b.Fakulte)
            .OrderBy(od => od.OgrenciID)
            .Select(od => new NotGirisRowVM
            {
                OgrenciID = od.OgrenciID,
                OgrenciAdSoyad = od.Ogrenci.Ad + " " + od.Ogrenci.Soyad,
                FakulteAd = od.Ogrenci.Bolum.Fakulte.FakulteAd,
                BolumAd = od.Ogrenci.Bolum.BolumAd,
                Yil = od.Yil,
                Yariyil = od.Yariyil,
                Vize = od.Vize,
                Final = od.Final
            })
            .ToListAsync();

        return View(vm);
    }

    // POST: /Notlar/Save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(NotGirisVM vm)
    {
        if (vm.DersID <= 0 || vm.Yil is null || vm.Yariyil is null)
            return RedirectToAction(nameof(Index));

        // basit doğrulama (0-100)
        foreach (var r in vm.Rows)
        {
            if (r.Vize is not null && (r.Vize < 0 || r.Vize > 100))
                ModelState.AddModelError("", $"Vize 0-100 aralığında olmalı. (Öğrenci: {r.OgrenciID})");

            if (r.Final is not null && (r.Final < 0 || r.Final > 100))
                ModelState.AddModelError("", $"Final 0-100 aralığında olmalı. (Öğrenci: {r.OgrenciID})");
        }

        if (!ModelState.IsValid)
        {
            // tekrar ders bilgilerini doldurmak için Manage'e dön
            return RedirectToAction(nameof(Manage), new { dersId = vm.DersID, yil = vm.Yil, yariyil = vm.Yariyil });
        }

        short yil = vm.Yil.Value;
        byte yariyil = vm.Yariyil.Value;

        // İlgili dönem + ders kayıtlarını çekip güncelle
        var ids = vm.Rows.Select(x => x.OgrenciID).ToList();

        var kayitlar = await _context.OgrenciDersler
            .Where(od => od.DersID == vm.DersID && od.Yil == yil && od.Yariyil == yariyil && ids.Contains(od.OgrenciID))
            .ToListAsync();

        foreach (var od in kayitlar)
        {
            var row = vm.Rows.First(x => x.OgrenciID == od.OgrenciID);
            od.Vize = row.Vize;
            od.Final = row.Final;
        }

        await _context.SaveChangesAsync();

        TempData["Ok"] = "Notlar kaydedildi.";
        return RedirectToAction(nameof(Manage), new { dersId = vm.DersID, yil, yariyil });
    }

    private async Task FillDersDropdown(int? selectedId = null)
    {
        var dersler = await _context.Dersler
            .Include(d => d.Bolum)
                .ThenInclude(b => b.Fakulte)
            .OrderBy(d => d.Bolum.Fakulte.FakulteAd)
            .ThenBy(d => d.Bolum.BolumAd)
            .ThenBy(d => d.DersAd)
            .Select(d => new
            {
                d.DersID,
                Text = d.Bolum.Fakulte.FakulteAd + " - " + d.Bolum.BolumAd + " - " + d.DersAd
            })
            .ToListAsync();

        ViewBag.DersId = new SelectList(dersler, "DersID", "Text", selectedId);
    }
}
