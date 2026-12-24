
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class KitapTalep
    {
        public int Id { get; set; }

        public int KitapId { get; set; }
        public Kitap? Kitap { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        // "Beklemede", "Onaylandi", "Reddedildi", "Vazgecildi"
        [Required, StringLength(20)]
        public string Durum { get; set; } = "Beklemede";

        public string? AdminNotu { get; set; }

        public DateTime TalepTarihi { get; set; } = DateTime.Now;
        public DateTime? SonucTarihi { get; set; }

        // Kullanıcı sonucu gördüğünde okundu yapabilirsin
        public bool KullaniciGorduMu { get; set; } = false;
    }
}
