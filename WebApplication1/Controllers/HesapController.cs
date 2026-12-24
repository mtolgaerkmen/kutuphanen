using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HesapController : Controller
    {
        private readonly AppDbContext _context;

        public HesapController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Giris()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Giris(string email, string sifre)
        {
            // Kullaniciyi rol bilgisiyle birlikte veritabanindan cekiyoruz
            var kullanici = _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Email == email && k.Sifre == sifre);

            if (kullanici == null)
            {
                ViewBag.Hata = "E-posta veya şifre yanlış!";
                return View();
            }

            
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad);
            HttpContext.Session.SetString("Rol", kullanici.Rol.RolAdi);

            return RedirectToAction("Taleplerim", "Talep");
        }

        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Giris");
        }
    }
}