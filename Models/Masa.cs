using System.ComponentModel.DataAnnotations;

namespace QRMenuSiparis.Models
{
    public class Masa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Masa No")]
        public string MasaNo { get; set; }

        [Display(Name = "QR Kodu")]
        public string? QRCodu { get; set; }
    }
}
