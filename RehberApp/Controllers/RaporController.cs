using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehberApp.Data;

namespace RehberApp.Controllers;

[Authorize(Roles = "Admin")]
public class RaporController : Controller
{
    private readonly RehberContext _context;

    public RaporController(RehberContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ToplamKisi = await _context.Kisiler.CountAsync();
        ViewBag.ToplamBirim = await _context.Birimler.CountAsync();
        ViewBag.ToplamUnvan = await _context.Unvanlar.CountAsync();
        ViewBag.BirimsizKisi = await _context.Kisiler.CountAsync(k => k.BirimId == null);

        ViewBag.BirimDagilimi = await _context.Birimler
            .Select(b => new { b.Ad, Sayi = b.Kisiler.Count })
            .OrderByDescending(x => x.Sayi)
            .ToListAsync();

        ViewBag.UnvanDagilimi = await _context.Unvanlar
            .Select(u => new { u.Ad, Sayi = u.Kisiler.Count })
            .OrderByDescending(x => x.Sayi)
            .ToListAsync();

        ViewBag.SonEklenenler = await _context.Kisiler
            .Include(k => k.Birim)
            .OrderByDescending(k => k.Id)
            .Take(5)
            .ToListAsync();

        return View();
    }
}