using System.ComponentModel.DataAnnotations;

namespace QRMenuSiparis.Models
{
    public class Kategori
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        [Display(Name = "Sıra")]
        public int Sira { get; set; } = 0;

        public ICollection<Urun>? Urunler { get; set; }
    }
}
