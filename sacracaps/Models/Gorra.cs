using System.ComponentModel.DataAnnotations;

namespace sacracaps.Models;

public class Gorra
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public string Marca { get; set; } = string.Empty;
    [Required]
    public string UrlImagen {get; set;} = string.Empty;

    [Range(0, 10000)]
    public decimal Precio { get; set; }
    [Range(0, 1000)]
    public int Stock { get; set; }
}