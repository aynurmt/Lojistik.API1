namespace Lojistik.Web1.Models
{
    public class IlanViewModel
    {
        public int ID { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public string Nereden { get; set; } = string.Empty;
        public string Nereye { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public string Kategori { get; set; } = string.Empty;
    }
}