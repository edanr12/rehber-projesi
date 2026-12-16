using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehberApp.Data;
using RehberApp.Models;

namespace RehberApp.Controllers;

public class HesapController : Controller
{
        private readonly RehberContext _context;
    private readonly IConfiguration _config;

    public HesapController(RehberContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    private static string Normallestir(string? s) => (s ?? "").Trim().ToLower();

    // ---------- GİRİŞ ----------
    [AllowAnonymous]
    public IActionResult Giris()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(string eposta, string sifre)
    {
        var e = Normallestir(eposta);
        var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Eposta == e);

        if (kullanici == null || !SifreYardimci.Dogrula(sifre ?? "", kullanici.SifreHash))
        {
            ViewBag.Hata = "E-posta veya şifre hatalı.";
            return View();
        }
                   // Yönetici dışındakiler rehberde kayıtlı olmalı (rehberden silinen girişi kaybeder)
        if (kullanici.Rol != "Admin")
        {
            var rehberde = await _context.Kisiler.AnyAsync(k => k.Eposta.ToLower() == e);
            if (!rehberde)
            {
                ViewBag.Hata = "Bu e-posta rehberde kayıtlı değil, giriş yapamazsınız.";
                return View();
            }
        }
        var kimlik = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, kullanici.KullaniciAdi),
            new Claim(ClaimTypes.Email, kullanici.Eposta),
            new Claim(ClaimTypes.Role, kullanici.Rol)
        }, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik));

        return RedirectToAction("Index", "Home");
    }

    // ---------- KAYIT ----------
    [AllowAnonymous]
    public IActionResult KayitOl()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new KayitModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KayitOl(KayitModel model)
    {
        if (!KayitModel.Sorular.Contains(model.GuvenlikSorusu))
            ModelState.AddModelError(nameof(model.GuvenlikSorusu), "Listeden bir soru seçiniz.");

        if (!ModelState.IsValid)
            return View(model);

               var e = Normallestir(model.Eposta);
        if (await _context.Kullanicilar.AnyAsync(k => k.Eposta == e))
        {
            ModelState.AddModelError(nameof(model.Eposta), "Bu e-posta ile zaten kayıt var.");
            return View(model);
        }

        // 1) Yönetici kodu kontrolü (yonetici değişkeni burada tanımlanıyor)
        var yonetici = false;
        if (!string.IsNullOrWhiteSpace(model.YoneticiKodu))
        {
            var kod = _config["YoneticiKodu"];
            if (!string.IsNullOrEmpty(kod) && model.YoneticiKodu.Trim() == kod)
            {
                yonetici = true;
            }
            else
            {
                ModelState.AddModelError(nameof(model.YoneticiKodu), "Yönetici kodu hatalı.");
                return View(model);
            }
        }

        // 2) Yönetici değilse e-posta rehberde kayıtlı olmalı
        if (!yonetici)
        {
            var rehberde = await _context.Kisiler.AnyAsync(k => k.Eposta.ToLower() == e);
            if (!rehberde)
            {
                ModelState.AddModelError(nameof(model.Eposta),
                    "Bu e-posta rehberde kayıtlı değil. Kayıt olmak için rehberde kayıtlı olmanız gerekir.");
                return View(model);
            }
        }

        // 3) Hesabı oluştur
        _context.Kullanicilar.Add(new Kullanici
        {
            KullaniciAdi = model.AdSoyad.Trim(),
            Eposta = e,
            SifreHash = SifreYardimci.Hashle(model.Sifre),
            GuvenlikSorusu = model.GuvenlikSorusu,
            GuvenlikCevapHash = SifreYardimci.Hashle(Normallestir(model.GuvenlikCevabi)),
            Rol = yonetici ? "Admin" : "Kullanici"
        });
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Kayıt oluşturuldu. Şimdi giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Giris));
    }

    // ---------- ŞİFREMİ UNUTTUM ----------
    [AllowAnonymous]
    public IActionResult SifreUnuttum()
    {
        return View();
    }

    // 1. adım: e-posta girilir, güvenlik sorusu gösterilir
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreUnuttum(string eposta)
    {
        var e = Normallestir(eposta);
        var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Eposta == e);

        if (kullanici == null || string.IsNullOrEmpty(kullanici.GuvenlikSorusu))
        {
            ViewBag.Hata = "Bu e-posta ile kayıtlı bir hesap bulunamadı.";
            return View();
        }

        return View("SifreSifirla", new SifreSifirlaModel
        {
            Eposta = kullanici.Eposta,
            Soru = kullanici.GuvenlikSorusu
        });
    }

    // 2. adım: cevap doğruysa yeni şifre kaydedilir
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreSifirla(SifreSifirlaModel model)
    {
        var kullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(k => k.Eposta == Normallestir(model.Eposta));

        if (kullanici == null)
            return RedirectToAction(nameof(SifreUnuttum));

        model.Soru = kullanici.GuvenlikSorusu;

        if (!ModelState.IsValid)
            return View(model);

        if (!SifreYardimci.Dogrula(Normallestir(model.Cevap), kullanici.GuvenlikCevapHash))
        {
            ModelState.AddModelError(nameof(model.Cevap), "Güvenlik cevabı yanlış.");
            return View(model);
        }

        kullanici.SifreHash = SifreYardimci.Hashle(model.YeniSifre);
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Giris));
    }

    // ---------- ÇIKIŞ ----------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Giris));
    }
}
