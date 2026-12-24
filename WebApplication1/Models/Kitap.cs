namespace WebApplication1.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }
        public int SayfaSayisi { get; set; }

        // Kutuphanede mevcut (odunc verilebilir) kitap sayisi
        public int StokAdedi { get; set; }

        public int KategoriId { get; set; }
        public virtual Kategori Kategori { get; set; }

        public int YazarId { get; set; }
        public virtual Yazar Yazar { get; set; }
    }
}