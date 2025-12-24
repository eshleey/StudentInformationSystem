using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.ViewModels;

namespace StudentInformationSystem.Controllers;

public class RaporController : Controller
{
    private readonly AppDbContext _context;

    public RaporController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Rapor  -> sadece rapor seçimi
    public IActionResult Index()
    {
        return View();
    }

    // POST: /Rapor/Go -> seçime göre yönlendirme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Go(string rapor)
    {
        return rapor switch
        {
            "ogrenci" => RedirectToAction(nameof(OgrenciDersleri)),
            "donem" => RedirectToAction(nameof(DonemDersSayilari)),
            _ => RedirectToAction(nameof(Index))
        };
    }

    // GET: /Rapor/OgrenciDersleri
    public async Task<IActionResult> OgrenciDersleri()
    {
        await FillOgrenciDropdown();
        return View(); // Views/Rapor/OgrenciDersleri.cshtml
    }

    // POST: /Rapor/OgrenciDersleri
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OgrenciDersleri(int ogrenciId)
    {
        await FillOgrenciDropdown(ogrenciId);

        if (ogrenciId <= 0)
        {
            ModelState.AddModelError("", "Öğrenci seçiniz.");
            return View();
        }

        var rows = await _context.OgrenciDersler
            .Where(od => od.OgrenciID == ogrenciId)
            .Include(od => od.Ders)
                .ThenInclude(d => d.Bolum)
                    .ThenInclude(b => b.Fakulte)
            .Include(od => od.Ogrenci)
                .ThenInclude(o => o.Bolum)
                    .ThenInclude(b => b.Fakulte)
            .OrderByDescending(od => od.Yil)
            .ThenByDescending(od => od.Yariyil)
            .ThenBy(od => od.Ders.DersAd)
            .Select(od => new StudentCoursesRowVM
            {
                OgrenciID = od.OgrenciID,
                OgrenciAdSoyad = od.Ogrenci.Ad + " " + od.Ogrenci.Soyad,
                FakulteAd = od.Ogrenci.Bolum.Fakulte.FakulteAd,
                BolumAd = od.Ogrenci.Bolum.BolumAd,

                Yil = od.Yil,
                Yariyil = od.Yariyil,

                DersID = od.DersID,
                DersAd = od.Ders.DersAd,
                Vize = od.Vize,
                Final = od.Final
            })
            .ToListAsync();

        ViewBag.Rows = rows;
        return View();
    }

    // GET: /Rapor/DonemDersSayilari
    public IActionResult DonemDersSayilari()
    {
        ViewBag.DefaultYil = (short)DateTime.Now.Year;
        ViewBag.DefaultYariyil = (byte)1;
        return View(); // Views/Rapor/DonemDersSayilari.cshtml
    }

    // POST: /Rapor/DonemDersSayilari
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DonemDersSayilari(short yil, byte yariyil)
    {
        ViewBag.DefaultYil = yil;
        ViewBag.DefaultYariyil = yariyil;

        if (yil < 2000 || yil > 2100)
            ModelState.AddModelError("", "Yıl 2000-2100 aralığında olmalı.");

        if (yariyil is not (1 or 2))
            ModelState.AddModelError("", "Yarıyıl 1 veya 2 olmalı.");

        if (!ModelState.IsValid)
            return View();

        var rows = await _context.OgrenciDersler
            .Where(od => od.Yil == yil && od.Yariyil == yariyil)
            .Include(od => od.Ders)
                .ThenInclude(d => d.Bolum)
                    .ThenInclude(b => b.Fakulte)
            .GroupBy(od => new
            {
                od.DersID,
                od.Ders.DersAd,
                FakulteAd = od.Ders.Bolum.Fakulte.FakulteAd,
                BolumAd = od.Ders.Bolum.BolumAd
            })
            .Select(g => new CourseCountRowVM
            {
                DersID = g.Key.DersID,
                DersAd = g.Key.DersAd,
                FakulteAd = g.Key.FakulteAd,
                BolumAd = g.Key.BolumAd,
                OgrenciSayisi = g.Count()
            })
            .OrderByDescending(x => x.OgrenciSayisi)
            .ThenBy(x => x.DersAd)
            .ToListAsync();

        ViewBag.Rows = rows;
        return View();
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
