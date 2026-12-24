namespace WebApplication1.Models

{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }

        public int RolId { get; set; }
        public virtual Rol Rol { get; set; }
    }
}   