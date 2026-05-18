using System.ComponentModel.DataAnnotations;

namespace Lojistik.API1.Models
{
    public class Ilan
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string Baslik { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        [Required]
        public string Nereden { get; set; } = string.Empty;

        [Required]
        public string Nereye { get; set; } = string.Empty;

        [Required]
        public decimal Fiyat { get; set; }

        [Required]
        public string Kategori { get; set; } = string.Empty;
    }
}