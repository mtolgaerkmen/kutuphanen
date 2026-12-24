using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class TalepController : Controller
    {
        private readonly AppDbContext _context;

        public TalepController(AppDbContext context)
        {
            _context = context;
        }

        private int? AktifKullaniciId() => HttpContext.Session.GetInt32("KullaniciId");
        private bool YoneticiMi() => HttpContext.Session.GetString("Rol") == "Yönetici";

        // Kullanici kitabin yanindaki talepet dugmesiyle talep olusturur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Olustur(int kitapId)
        {
            var kullaniciId = AktifKullaniciId();
            if (!kullaniciId.HasValue)
                return RedirectToAction("Giris", "Hesap");

            var kitap = _context.Kitaplar.Find(kitapId);
            if (kitap == null)
            {
                TempData["Uyari"] = "Kitap bulunamadı!";
                return RedirectToAction("Index", "Kitap");
            }

            if (kitap.StokAdedi <= 0)
            {
                TempData["Uyari"] = "Bu kitap şu anda stokta bulunmuyor.";
                return RedirectToAction("Index", "Kitap");
            }

            var bekleyenTalep = _context.KitapTalepleri.Any(t =>
                t.KitapId == kitapId &&
                t.KullaniciId == kullaniciId.Value &&
                t.Durum == TalepDurumlari.Beklemede);

            if (bekleyenTalep)
            {
                TempData["Uyari"] = "Bu kitap için zaten bekleyen bir talebiniz var.";
                return RedirectToAction("Index", "Kitap");
            }

            _context.KitapTalepleri.Add(new KitapTalep
            {
                KitapId = kitapId,
                KullaniciId = kullaniciId.Value,
                TalepTarihi = DateTime.Now,
                Durum = TalepDurumlari.Beklemede,
                KullaniciGorduMu = true
            });
            _context.SaveChanges();

            TempData["Basari"] = $"\"{kitap.KitapAdi}\" için talebiniz oluşturuldu. Yönetici kararını bekleyin.";
            return RedirectToAction("Index", "Kitap");
        }

        // Kullanici kendi taleplerini ve yeni onay red bildirimi önüne duser
        public IActionResult Taleplerim()
        {
            var kullaniciId = AktifKullaniciId();
            if (!kullaniciId.HasValue)
                return RedirectToAction("Giris", "Hesap");

            var talepler = _context.KitapTalepleri
                .Include(t => t.Kitap)
                .Where(t => t.KullaniciId == kullaniciId.Value)
                .OrderByDescending(t => t.TalepTarihi)
                .ToList();

            var yeniSonuclar = talepler
                .Where(t => (t.Durum == TalepDurumlari.Onaylandi || t.Durum == TalepDurumlari.Reddedildi)
                            && !t.KullaniciGorduMu)
                .ToList();

            if (yeniSonuclar.Count > 0)
            {
                ViewBag.YeniBildirimSayisi = yeniSonuclar.Count;
                ViewBag.YeniSonuclar = yeniSonuclar;

                foreach (var t in yeniSonuclar)
                    t.KullaniciGorduMu = true;

                _context.SaveChanges();
            }
            else
            {
                ViewBag.YeniBildirimSayisi = 0;
            }

            return View(talepler);
        }

        // Kullanici bekleyen talepten vazgecer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vazgec(int id)
        {
            var kullaniciId = AktifKullaniciId();
            if (!kullaniciId.HasValue)
                return RedirectToAction("Giris", "Hesap");

            var talep = _context.KitapTalepleri
                .FirstOrDefault(t => t.Id == id && t.KullaniciId == kullaniciId.Value);

            if (talep == null || talep.Durum != TalepDurumlari.Beklemede)
            {
                TempData["Uyari"] = "Sadece bekleyen taleplerden vazgeçebilirsiniz.";
                return RedirectToAction("Taleplerim");
            }

            talep.Durum = TalepDurumlari.Vazgecildi;
            talep.SonucTarihi = DateTime.Now;
            talep.KullaniciGorduMu = true;
            _context.SaveChanges();

            TempData["Basari"] = "Talebinizden vazgeçildi.";
            return RedirectToAction("Taleplerim");
        }

        // Yonetici tum talepleri gorur ve degerlendirir
        public IActionResult Index()
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Talepleri görüntüleme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index", "Kitap");
            }

            ViewBag.AdSoyad = HttpContext.Session.GetString("AdSoyad");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");

            var talepler = _context.KitapTalepleri
                .Include(t => t.Kitap)
                .Include(t => t.Kullanici)
                .ToList()
                .OrderBy(t => t.Durum == TalepDurumlari.Beklemede ? 0 : 1)
                .ThenByDescending(t => t.TalepTarihi)
                .ToList();

            return View(talepler);
        }

        // Talebi kabul et stoktan bir adet dusulur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Onayla(int id, string? adminNotu)
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Talep değerlendirme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index", "Kitap");
            }

            using var islem = _context.Database.BeginTransaction();

            var talep = _context.KitapTalepleri
                .Include(t => t.Kitap)
                .FirstOrDefault(t => t.Id == id);

            if (talep == null || talep.Durum != TalepDurumlari.Beklemede)
            {
                TempData["Uyari"] = "Talep bulunamadı veya daha önce değerlendirilmiş.";
                islem.Rollback();
                return RedirectToAction("Index");
            }

            if (talep.Kitap == null || talep.Kitap.StokAdedi <= 0)
            {
                TempData["Uyari"] = "Bu kitabın stoğu kalmadığı için talep kabul edilemez.";
                islem.Rollback();
                return RedirectToAction("Index");
            }

            talep.Kitap.StokAdedi--;
            talep.Durum = TalepDurumlari.Onaylandi;
            talep.AdminNotu = string.IsNullOrWhiteSpace(adminNotu) ? "Talebiniz onaylandı." : adminNotu.Trim();
            talep.SonucTarihi = DateTime.Now;
            talep.KullaniciGorduMu = false;

            _context.SaveChanges();
            islem.Commit();

            TempData["Basari"] = $"\"{talep.Kitap.KitapAdi}\" talebi kabul edildi ve stoktan 1 adet düşüldü.";
            return RedirectToAction("Index");
        }

        // Talebi reddet  stok degismez
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reddet(int id, string? adminNotu)
        {
            if (!YoneticiMi())
            {
                TempData["Uyari"] = "Talep değerlendirme yetkisi sadece Yönetici rolündedir!";
                return RedirectToAction("Index", "Kitap");
            }

            var talep = _context.KitapTalepleri
                .Include(t => t.Kitap)
                .FirstOrDefault(t => t.Id == id);

            if (talep == null || talep.Durum != TalepDurumlari.Beklemede)
            {
                TempData["Uyari"] = "Talep bulunamadı veya daha önce değerlendirilmiş.";
                return RedirectToAction("Index");
            }

            talep.Durum = TalepDurumlari.Reddedildi;
            talep.AdminNotu = string.IsNullOrWhiteSpace(adminNotu) ? "Talebiniz reddedildi." : adminNotu.Trim();
            talep.SonucTarihi = DateTime.Now;
            talep.KullaniciGorduMu = false;

            _context.SaveChanges();

            TempData["Basari"] = $"\"{talep.Kitap?.KitapAdi}\" talebi reddedildi.";
            return RedirectToAction("Index");
        }
    }
}
