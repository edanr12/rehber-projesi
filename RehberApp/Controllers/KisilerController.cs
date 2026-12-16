using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehberApp.Data;
using RehberApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace RehberApp.Controllers;

public class KisilerController : Controller
{
    private readonly RehberContext _context;

    public KisilerController(RehberContext context)
    {
        _context = context;
    }

    private async Task BirimleriYukle(int? seciliBirimId = null)
    {
        var birimler = await _context.Birimler.OrderBy(b => b.Ad).ToListAsync();
        ViewBag.BirimId = new SelectList(birimler, "Id", "Ad", seciliBirimId);
    }

    private async Task UnvanlariYukle(int? seciliUnvanId = null)
    {
        var unvanlar = await _context.Unvanlar.OrderBy(u => u.Ad).ToListAsync();
        ViewBag.UnvanId = new SelectList(unvanlar, "Id", "Ad", seciliUnvanId);
    }
       // Aynı e-posta veya telefonla başka kayıt var mı? Varsa hata ekler.
    private async Task<bool> MukerrerVarMi(Kisi kisi)
    {
        var e = (kisi.Eposta ?? "").Trim().ToLower();
        var t = (kisi.Telefon ?? "").Trim();
        var mukerrer = false;

        var ayniEposta = await _context.Kisiler
            .FirstOrDefaultAsync(k => k.Id != kisi.Id && k.Eposta.ToLower() == e);
        if (ayniEposta != null)
        {
            ModelState.AddModelError(nameof(kisi.Eposta),
                $"Bu e-posta zaten kayıtlı: {ayniEposta.Ad} {ayniEposta.Soyad}");
            mukerrer = true;
        }

        var ayniTelefon = await _context.Kisiler
            .FirstOrDefaultAsync(k => k.Id != kisi.Id && k.Telefon == t);
        if (ayniTelefon != null)
        {
            ModelState.AddModelError(nameof(kisi.Telefon),
                $"Bu telefon zaten kayıtlı: {ayniTelefon.Ad} {ayniTelefon.Soyad}");
            mukerrer = true;
        }

        return mukerrer;
    }
    private IQueryable<Kisi> Filtrele(string? arama, int? birimId)
    {
        var sorgu = _context.Kisiler
            .Include(k => k.Birim)
            .Include(k => k.Unvan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var kelime = arama.Trim().ToLower();
            sorgu = sorgu.Where(k =>
                k.Ad.ToLower().Contains(kelime) ||
                k.Soyad.ToLower().Contains(kelime) ||
                k.Eposta.ToLower().Contains(kelime) ||
                k.Telefon.Contains(kelime) ||
                (k.Unvan != null && k.Unvan.Ad.ToLower().Contains(kelime)) ||
                (k.Birim != null && k.Birim.Ad.ToLower().Contains(kelime)));
        }

        if (birimId.HasValue)
        {
            sorgu = sorgu.Where(k => k.BirimId == birimId.Value);
        }

        return sorgu;
    }

    // Liste, arama ve filtre
    public async Task<IActionResult> Index(string? arama, int? birimId)
    {
        await BirimleriYukle(birimId);
        ViewBag.Arama = arama;

        var kisiler = await Filtrele(arama, birimId)
            .OrderByDescending(k => k.Id)
            .ToListAsync();

        return View(kisiler);
    }

    // CSV indirme
    public async Task<IActionResult> CsvIndir(string? arama, int? birimId)
    {
        var kisiler = await Filtrele(arama, birimId)
            .OrderByDescending(k => k.Id)
            .ToListAsync();

        static string Temizle(string? deger)
        {
            var d = (deger ?? "").Replace("\"", "\"\"");
            return $"\"{d}\"";
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Ad;Soyad;E-posta;Telefon;Unvan;Birim");
        foreach (var k in kisiler)
        {
            var telefon = "=\"" + k.Telefon + "\"";
            sb.AppendLine(string.Join(";",
                Temizle(k.Ad),
                Temizle(k.Soyad),
                Temizle(k.Eposta),
                telefon,
                Temizle(k.Unvan?.Ad),
                Temizle(k.Birim?.Ad)));
        }

        var bytes = new System.Text.UTF8Encoding(true).GetPreamble()
            .Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();

        return File(bytes, "text/csv", "rehber.csv");
    }

    // Ekleme formu
   // Ekleme formu
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Create()
{
        await BirimleriYukle();
        await UnvanlariYukle();
        return View();
    }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
        [Bind("Ad,Soyad,Eposta,Telefon,UnvanId,BirimId,Aciklama")] Kisi kisi)
    {
                 if (ModelState.IsValid)
            await MukerrerVarMi(kisi);

        if (!ModelState.IsValid)
        {
            await BirimleriYukle(kisi.BirimId);
            await UnvanlariYukle(kisi.UnvanId);
            return View(kisi);
        }

        _context.Kisiler.Add(kisi);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

       // Düzenleme formu
    public async Task<IActionResult> Edit(int id)
    {
        var kisi = await _context.Kisiler.FindAsync(id);
        if (kisi == null) return NotFound();

        await BirimleriYukle(kisi.BirimId);
        await UnvanlariYukle(kisi.UnvanId);
        return View(kisi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Ad,Soyad,Eposta,Telefon,UnvanId,BirimId,Aciklama")] Kisi kisi)
    {
        if (id != kisi.Id) return NotFound();

        // Kullanıcı sadece açıklamayı değiştirebilir
        if (!User.IsInRole("Admin"))
        {
            var mevcut = await _context.Kisiler.FindAsync(id);
            if (mevcut == null) return NotFound();

            if (kisi.Aciklama != null && kisi.Aciklama.Length > 500)
            {
                ModelState.AddModelError(nameof(kisi.Aciklama), "Açıklama en fazla 500 karakter olabilir.");
                await BirimleriYukle(mevcut.BirimId);
                await UnvanlariYukle(mevcut.UnvanId);
                return View(mevcut);
            }

            mevcut.Aciklama = kisi.Aciklama;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
                  if (ModelState.IsValid)
            await MukerrerVarMi(kisi); 
        if (!ModelState.IsValid)
        {
            await BirimleriYukle(kisi.BirimId);
            await UnvanlariYukle(kisi.UnvanId);
            return View(kisi);
        }

        _context.Update(kisi);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Silme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var kisi = await _context.Kisiler.FindAsync(id);
        if (kisi != null)
        {
            _context.Kisiler.Remove(kisi);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}