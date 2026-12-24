using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Yazar
    {
        public int Id { get; set; }
        public string YazarAdSoyad { get; set; }

        public virtual ICollection<Kitap> Kitaplar { get; set; }
    }
}