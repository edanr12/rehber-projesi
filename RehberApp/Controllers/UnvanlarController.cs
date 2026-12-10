using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehberApp.Data;
using RehberApp.Models;

namespace RehberApp.Controllers;

public class UnvanlarController : Controller
{
    private readonly RehberContext _context;

    public UnvanlarController(RehberContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Unvanlar.OrderBy(u => u.Ad).ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad")] Unvan unvan)
    {
        if (!ModelState.IsValid) return View(unvan);
        _context.Unvanlar.Add(unvan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var unvan = await _context.Unvanlar.FindAsync(id);
        if (unvan == null) return NotFound();
        return View(unvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad")] Unvan unvan)
    {
        if (id != unvan.Id) return NotFound();
        if (!ModelState.IsValid) return View(unvan);
        _context.Update(unvan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var unvan = await _context.Unvanlar.Include(u => u.Kisiler).FirstOrDefaultAsync(u => u.Id == id);
        if (unvan != null)
        {
            _context.Unvanlar.Remove(unvan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}