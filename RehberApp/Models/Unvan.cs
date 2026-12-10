using System.ComponentModel.DataAnnotations;

namespace RehberApp.Models;

public class Unvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ünvan adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ünvan adı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    public List<Kisi> Kisiler { get; set; } = new();
}