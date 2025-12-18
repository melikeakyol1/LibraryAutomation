using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace MvcKutuphane.Controllers
{
    public class OduncController : Controller
    {
        // GET: Odunc
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index()
        {
            var degerler = db.Ödünç.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult OduncVer()
        {
            List<SelectListItem> deger1 = (from x in db.Üye.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.Üye_Ad + " " + x.Üye_Soyad,
                                               Value = x.Üye_ID.ToString()
                                           }).ToList();
            List<SelectListItem> deger2 = (from y in db.Kitap.ToList()
                                           select new SelectListItem
                                           {
                                               Text = y.Kitap_Ad,
                                               Value = y.Kitap_ISBN.ToString()
                                           }).ToList();

            List<SelectListItem> deger3 = (from z in db.Personel.ToList()
                                           select new SelectListItem
                                           {
                                               Text = z.Personel_Ad,
                                               Value = z.Personel_ID.ToString()
                                           }).ToList();

            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;
            return View();
        }
        [HttpPost]
        public ActionResult OduncVer(Ödünç p)
        {
            var d1 = db.Üye.Where(x => x.Üye_ID == p.Üye.Üye_ID).FirstOrDefault();
            var d2 = db.Kitap.Where(y => y.Kitap_ISBN == p.Kitap.Kitap_ISBN).FirstOrDefault();
            p.Üye = d1;
            p.Kitap = d2;
            db.Ödünç.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
            public ActionResult Odunciade(Ödünç p)
        {
            var odn = db.Ödünç.Find(p.Ödünç_ID);

            if (odn == null)
            {
                ViewBag.dgr = "Kayıt bulunamadı.";
                return View("Odunciade"); // veya başka bir hata sayfası
            }

            if (odn.Teslim_Tarihi == null || odn.Alış_Tarihi == null)
            {
                ViewBag.dgr = "Tarih bilgileri eksik.";
                return View("Odunciade", odn);
            }

            DateTime teslimTarih = DateTime.Now;
            DateTime alisTarih = (DateTime)odn.Alış_Tarihi;
            TimeSpan fark = teslimTarih - alisTarih;

            ViewBag.dgr = fark.TotalDays;
            return View("Odunciade", odn);
        }


        public ActionResult OduncGuncelle(Ödünç p)
        {
            var hrk = db.Ödünç.Find(p.Ödünç_ID);

            if (hrk == null)
            {
                ViewBag.dgr = "Kayıt bulunamadı.";
                return View("Odunciade"); // veya özel bir hata sayfası
            }

            hrk.Teslim_Tarihi = DateTime.Now;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
