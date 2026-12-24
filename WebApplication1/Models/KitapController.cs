using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class KitapController : Controller
    {
        private readonly AppDbContext _context;

        public KitapController(AppDbContext context)
        {
            _context = context;
        }

        
        private bool YoneticiMi()
        {
            return HttpContext.Session.GetString("Rol") == "Yönetici";
        }

        // Tum kitaplar listelenir 
        public IActionResult Index()
        {
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
            ViewBag.AdSoyad = HttpContext.Session.GetString("AdSoyad");

            var kitaplar = _context.Kitaplar
                .Include(k => k.Kategori)
                .Include(k => k.Yazar)
                .ToList();

            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            ViewBag.BekleyenBildirimSayisi = kullaniciId.HasValue
                ? _context.KitapTalepleri.Count(t =>
                    t.KullaniciId == kullaniciId.Value &&
                    (t.Durum == TalepDurumlari.Onaylandi || t.Durum == TalepDurumlari.Reddedildi) &&
                    !t.KullaniciGorduMu)
                : 0;

            ViewBag.BekleyenTalepler = kullaniciId.HasValue
                ? _context.KitapTalepleri
                    .Where(t => t.KullaniciId == kullaniciId.Value && t.Durum == TalepDurumlari.Beklemede)
                    .ToDictionary(t => t.KitapId, t => t.Id)
                : new Dictionary<int, int>();

            ViewBag.BekleyenTalepSayisi = YoneticiMi()
                ? _context.KitapTalepleri.Count(t => t.Durum == TalepDurumlari.Beklemede)
                : 0;

            return View(kitaplar);
        }

        // Yeni kitap ekleme sayfasi 
        public IActionResult Ekle()
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Kitap ekleme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index");
            }

            ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi");
            ViewBag.Yazarlar = new SelectList(_context.Yazarlar, "Id", "YazarAdSoyad");
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Kitap kitap)
        {
            if (!YoneticiMi())
            {
                return RedirectToAction("Index");
            }

            if (kitap.StokAdedi < 0)
            {
                ModelState.AddModelError(nameof(kitap.StokAdedi), "Mevcut adet negatif olamaz.");
                ViewBag.Kategoriler = new SelectList(_context.Kategoriler, "Id", "KategoriAdi");
                ViewBag.Yazarlar = new SelectList(_context.Yazarlar, "Id", "YazarAdSoyad");
                return View(kitap);
            }

            _context.Kitaplar.Add(kitap);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Mevcut kitap adedini guncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StokGuncelle(int id, int stokAdedi)
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Adet güncelleme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index");
            }

            if (stokAdedi < 0)
            {
                TempData["Uyari"] = "Mevcut adet negatif olamaz!";
                return RedirectToAction("Index");
            }

            var kitap = _context.Kitaplar.Find(id);
            if (kitap == null)
            {
                TempData["Uyari"] = "Kitap bulunamadı!";
                return RedirectToAction("Index");
            }

            kitap.StokAdedi = stokAdedi;
            _context.SaveChanges();

            TempData["Basari"] = $"\"{kitap.KitapAdi}\" için mevcut adet {stokAdedi} olarak güncellendi.";
            return RedirectToAction("Index");
        }

        // Kitap silme 
        public IActionResult Sil(int id)
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Kitap silme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index");
            }

            var kitap = _context.Kitaplar.Find(id);
            if (kitap != null)
            {
                _context.Kitaplar.Remove(kitap);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}