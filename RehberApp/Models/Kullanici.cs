using System.ComponentModel.DataAnnotations;

namespace RehberApp.Models;

public class Kullanici
{
    public int Id { get; set; }

    // Ad Soyad (menüde görünür)
    [Required]
    [StringLength(100)]
    public string KullaniciAdi { get; set; } = string.Empty;

    // Giriş için kullanılır
    public string Eposta { get; set; } = string.Empty;

    [Required]
    public string SifreHash { get; set; } = string.Empty;

    public string GuvenlikSorusu { get; set; } = string.Empty;
    public string GuvenlikCevapHash { get; set; } = string.Empty;

    // "Admin" veya "Kullanici"
    [Required]
    public string Rol { get; set; } = "Kullanici";
}