using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehberApp.Models;

public class Kisi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "E-posta 'ornek@alanadi.com' biçiminde olmalıdır.")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "Telefon sadece rakam içermeli ve 11 haneli olmalıdır (örn. 05071234567).")]
    public string Telefon { get; set; } = string.Empty;

    // Eski yazılı ünvan sütunu (sadece eski kayıtları taşımak için tutuluyor)
    [Column("Unvan")]
    public string? EskiUnvan { get; set; }

    [Required(ErrorMessage = "Ünvan seçmelisiniz.")]
    public int? UnvanId { get; set; }
    public Unvan? Unvan { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "Birim seçmelisiniz.")]
    public int? BirimId { get; set; }
    public Birim? Birim { get; set; }
}
