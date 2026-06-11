using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QRMenuSiparis.Models
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public string? Icerik { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Fiyat { get; set; }

        [Display(Name = "Resim")]
        public string? ResimYolu { get; set; }

        [Required]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public Kategori? Kategori { get; set; }
    }
}
