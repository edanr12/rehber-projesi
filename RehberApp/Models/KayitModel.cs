using System.ComponentModel.DataAnnotations;

namespace RehberApp.Models;

public class KayitModel
{
    public static readonly string[] Sorular =
    {
        "İlk evcil hayvanınızın adı nedir?",
        "İlkokul öğretmeninizin soyadı nedir?",
        "Doğduğunuz şehir neresidir?",
        "En sevdiğiniz yemek nedir?"
    };

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad en az 3 karakter olmalıdır.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare("Sifre", ErrorMessage = "Şifreler aynı değil.")]
    [DataType(DataType.Password)]
    public string SifreTekrar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Güvenlik sorusu seçiniz.")]
    public string GuvenlikSorusu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Güvenlik cevabı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Cevap en az 2 karakter olmalıdır.")]
    public string GuvenlikCevabi { get; set; } = string.Empty;

    public string? YoneticiKodu { get; set; }
}

public class SifreSifirlaModel
{
    public string Eposta { get; set; } = string.Empty;
    public string Soru { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cevap zorunludur.")]
    public string Cevap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string YeniSifre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare("YeniSifre", ErrorMessage = "Şifreler aynı değil.")]
    [DataType(DataType.Password)]
    public string YeniSifreTekrar { get; set; } = string.Empty;
}