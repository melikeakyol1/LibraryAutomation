using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace Library.Controllers
{
    public class YazarController : Controller
    {
        // GET: Yazar
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index()
        {
            var degerler = db.Yazar.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YazarEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YazarEkle(Yazar p)
        {
            if (!ModelState.IsValid)
            {
                return View("YazarEkle");
            }
            db.Yazar.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult YazarSil(int id)
        {
            var yazar = db.Yazar.Find(id);
            db.Yazar.Remove(yazar);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult YazarGetir(int id)
        {
            var yzr = db.Yazar.Find(id);
            return View("YazarGetir", yzr);
        }
        public ActionResult YazarGuncelle(Yazar p)
        {
            var yzr = db.Yazar.Find(p.Yazar_ID);
            yzr.Yazar1 = p.Yazar1;
            
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult YazarKitaplar(int id)
        {
            var kitaplar = db.Kitap.Where(k => k.Yazar_ID == id).ToList();
            var yazarAdi = db.Yazar
                .Where(y => y.Yazar_ID == id)
                .Select(y => y.Yazar1)
                .FirstOrDefault();
            ViewBag.yazar = yazarAdi;
            return View(kitaplar);
        }

    }
}