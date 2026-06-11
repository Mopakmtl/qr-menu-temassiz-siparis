using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QRMenuSiparis.Models
{
    public class SiparisDetay
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SiparisId { get; set; }

        [ForeignKey("SiparisId")]
        public Siparis? Siparis { get; set; }

        [Required]
        public int UrunId { get; set; }

        [ForeignKey("UrunId")]
        public Urun? Urun { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Adet { get; set; } = 1;

        [Display(Name = "Anlık Fiyat")]
        public decimal AnlikFiyat { get; set; }
    }
}
