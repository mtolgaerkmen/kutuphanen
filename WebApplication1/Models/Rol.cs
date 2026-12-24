using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string RolAdi { get; set; } 

        public virtual ICollection<Kullanici> Kullanicilar { get; set; }
    }
}