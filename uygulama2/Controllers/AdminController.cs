using Microsoft.AspNetCore.Mvc;
using uygulama2.Data;
using uygulama2.Models;

namespace uygulama2.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext db;

        private readonly IWebHostEnvironment env;
        public AdminController(AppDbContext context,IWebHostEnvironment environment)
        {
            db = context;
            env = environment;
        }
        public IActionResult KayitOl()
        {

            return View();
        }
        [HttpPost]
        public IActionResult KayitOl(string kullanici, string sifre)
        {
            Kullanicilar kl = new Kullanicilar();
            kl.kullaniciAdi = kullanici;
            kl.sifre = sifre;
            db.Kullanicilar.Add(kl);
            db.SaveChanges();
            return RedirectToAction("Giris", "Admin");
        }
        public IActionResult Giris()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Giris(string kullanici, string sifre)
        {
            var dogru = db.Kullanicilar.FirstOrDefault(x => x.kullaniciAdi == kullanici && x.sifre == sifre);
            if (dogru == null)
            {
                return View();
            }
            HttpContext.Session.SetInt32("id", dogru.Id);
            HttpContext.Session.SetString("kullanici", dogru.kullaniciAdi);
            return RedirectToAction("index");
        }
        public bool  kontrol() 
        {
            var id = HttpContext.Session.GetInt32("id");
            var kullanici = HttpContext.Session.GetString("kullanici");
            if (id == null || kullanici == null)
            {
               return false;
            }
           return true;
        }
        public IActionResult index()
        {
            if(!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            return View();
        }
        public IActionResult ProjeEkle()
        {
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            return View();
        }
        [HttpPost]
        public IActionResult ProjeEkle(string baslik,string aciklama,IFormFile gorsel)
        {
            if(string.IsNullOrEmpty(baslik) || string.IsNullOrEmpty(aciklama))
            {
                ViewBag.Hata = "Başlık Yada Açıklama Boş Olamaz";
            }
            if(gorsel==null || gorsel.Length == 0)
            {
                ViewBag.Hata = "Görsel Boş Olamaz";
            }
            string uzanti = Path.GetExtension(gorsel.FileName).ToLowerInvariant();
            string[] izinliUzantilar =
            {
                ".jpg",".jpeg",".png",".webp"
            };
            if (!izinliUzantilar.Contains(uzanti))
            {
                ViewBag.Hata = "Görsel türü jpg, jpeg, png, webp olmalıdır";
            }
            if (gorsel.Length > 5 * 1024 * 1024)
            {
                ViewBag.Hata = "boyutu 5mb den az olmalıdır";
            }
            string dosyaAdi = Guid.NewGuid().ToString()+uzanti;
            string klasoryolu = Path.Combine(env.WebRootPath, "img");
            Directory.CreateDirectory(klasoryolu);
            string dosyaYolu = Path.Combine(klasoryolu, dosyaAdi);
            using(FileStream stream=new FileStream(dosyaYolu, FileMode.CreateNew))
            {
                gorsel.CopyTo(stream);
            }

            Hizmetler hz = new Hizmetler();
            hz.Adi = baslik;
            hz.Aciklama = aciklama;
            hz.Resim = "img/" + dosyaAdi;
            db.Hizmetler.Add(hz);
            db.SaveChanges();
            return RedirectToAction("Projeler");
        }
        [HttpGet]
        public IActionResult ProjeDuzenle(int id) 
        {
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            var veri=db.Hizmetler.FirstOrDefault(x => x.Id == id);

            return View(veri);
        }
        [HttpPost]
        public IActionResult ProjeDuzenle(int id, string baslik, string aciklama, IFormFile gorsel) 
        {             
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            if (gorsel == null || gorsel.Length == 0)
            {
                var gnc = db.Hizmetler.FirstOrDefault(x => x.Id == id);
                gnc.Adi = baslik;
                gnc.Aciklama = aciklama;
                db.SaveChanges();
                return RedirectToAction("Projeler");
            }
            string uzanti = Path.GetExtension(gorsel.FileName).ToLowerInvariant();
            string[] izinliUzantilar =
            {
                ".jpg",".jpeg",".png",".webp"
            };
            if (!izinliUzantilar.Contains(uzanti))
            {
                ViewBag.Hata = "Görsel türü jpg, jpeg, png, webp olmalıdır";
            }
            if (gorsel.Length > 5 * 1024 * 1024)
            {
                ViewBag.Hata = "boyutu 5mb den az olmalıdır";
            }
            string dosyaAdi = Guid.NewGuid().ToString() + uzanti;
            string klasoryolu = Path.Combine(env.WebRootPath, "img");
            Directory.CreateDirectory(klasoryolu);
            string dosyaYolu = Path.Combine(klasoryolu, dosyaAdi);
            using (FileStream stream = new FileStream(dosyaYolu, FileMode.CreateNew))
            {
                gorsel.CopyTo(stream);
            }
            
            var guncel = db.Hizmetler.FirstOrDefault(x => x.Id == id);
            string yol = Path.Combine(env.WebRootPath, guncel.Resim);
            guncel.Adi = baslik;
            guncel.Aciklama = aciklama;
            guncel.Resim = "img/" + dosyaAdi;
            db.SaveChanges();
            if(yol != null && System.IO.File.Exists(yol))
            {
                System.IO.File.Delete(yol);
            }
            return RedirectToAction("Projeler");
        }

        public IActionResult Projeler()
        {
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            List<Hizmetler> proje = db.Hizmetler.ToList();
            return View(proje);
        }
       
        public IActionResult ProjeSil(int id)
        {
            if (!kontrol()) 
            {
                return RedirectToAction("Giris", "Admin"); 
            }
            var proje= db.Hizmetler.FirstOrDefault(x => x.Id == id);
            if (proje == null)
            {
                return NotFound();
            }
            
            string dosyaYolu = Path.Combine(env.WebRootPath,proje.Resim);
            db.Hizmetler.Remove(proje);
            db.SaveChanges();
            if(dosyaYolu!=null && System.IO.File.Exists(dosyaYolu))
            {
                System.IO.File.Delete(dosyaYolu);
            }
            return RedirectToAction("Projeler");

        }
       [HttpGet]
        public IActionResult Ayarlar()
        {
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            var ayarlar = db.Ayarlar.FirstOrDefault();
            return View(ayarlar);
        }
        [HttpPost]
        public IActionResult Ayarlar(string Adi,string aciklama,string facebook,string twitter,string linkedn,string instagram,string email,string telefon,string adres, IFormFile logo, IFormFile favicon)
        {
            if (!kontrol())
            {
                return RedirectToAction("Giris", "Admin");
            }
            var ayar = db.Ayarlar.FirstOrDefault();
            ayar.Adi = Adi;
            ayar.Aciklama = aciklama;
            ayar.Facebook = facebook;
            ayar.Twitter = twitter;
            ayar.Linkedin = linkedn;
            ayar.Instagram = instagram;
            ayar.Email = email;
            ayar.Telefon = telefon;
            ayar.Adres = adres;
            if (logo != null && favicon != null && logo.Length != 0 && favicon.Length != 0)
            {
                string uzanti = Path.GetExtension(logo.FileName).ToLowerInvariant();
                string[] izinliUzantilar =
                {
                ".jpg",".jpeg",".png",".webp"
            };
                if (!izinliUzantilar.Contains(uzanti))
                {
                    ViewBag.Hata = "Görsel türü jpg, jpeg, png, webp olmalıdır";
                }
                if (logo.Length > 5 * 1024 * 1024)
                {
                    ViewBag.Hata = "boyutu 5mb den az olmalıdır";
                }
                string dosyaAdi = Guid.NewGuid().ToString() + uzanti;
                string klasoryolu = Path.Combine(env.WebRootPath, "img");
                Directory.CreateDirectory(klasoryolu);
                string dosyaYolu = Path.Combine(klasoryolu, dosyaAdi);
                using (FileStream stream = new FileStream(dosyaYolu, FileMode.CreateNew))
                {
                    logo.CopyTo(stream);
                }
                ayar.Logo = "img/" + dosyaAdi;
                uzanti = Path.GetExtension(favicon.FileName).ToLowerInvariant();
                string[] izinliUzantilari =
                {
                ".jpg",".jpeg",".png",".webp"
            };
                if (!izinliUzantilari.Contains(uzanti))
                {
                    ViewBag.Hata = "Görsel türü jpg, jpeg, png, webp olmalıdır";
                }
                if (favicon.Length > 5 * 1024 * 1024)
                {
                    ViewBag.Hata = "boyutu 5mb den az olmalıdır";
                }
                dosyaAdi = Guid.NewGuid().ToString() + uzanti;
                klasoryolu = Path.Combine(env.WebRootPath, "img");
                Directory.CreateDirectory(klasoryolu);
                dosyaYolu = Path.Combine(klasoryolu, dosyaAdi);
                using (FileStream stream = new FileStream(dosyaYolu, FileMode.CreateNew))
                {
                    favicon.CopyTo(stream);
                }
                ayar.Favicon = "img/" + dosyaAdi;
            }
           
            db.SaveChanges();
            return View(ayar);
        }
    }
}
