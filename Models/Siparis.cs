using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QRMenuSiparis.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        public int? MasaId { get; set; }

        [ForeignKey("MasaId")]
        public Masa? Masa { get; set; }

        [Required]
        public DateTime Tarih { get; set; } = DateTime.Now;

        [Required]
        public string Durum { get; set; } = "Mutfakta";

        [Display(Name = "Toplam Tutar")]
        public decimal ToplamTutar { get; set; } = 0;

        public ICollection<SiparisDetay>? SiparisDetaylari { get; set; }
    }
}
