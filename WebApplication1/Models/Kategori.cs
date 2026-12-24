using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; }

        public virtual ICollection<Kitap> Kitaplar { get; set; }
    }
}