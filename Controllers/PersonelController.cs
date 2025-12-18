using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;

namespace Library.Controllers
{
    public class PersonelController : Controller
    {
        LibraryAutomationEntities db = new LibraryAutomationEntities();

        // GET: Personel
        public ActionResult Index()
        {
            var degerler = db.Personel.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult PersonelEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PersonelEkle(Personel p)
        {
            if (!ModelState.IsValid)
            {
                return View("PersonelEkle");
            }
            db.Personel.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index"); // Burayı da Index'e yönlendirmen daha iyi olur
        }

        public ActionResult PersonelSil(int id)
        {
            var person = db.Personel.Find(id);
            db.Personel.Remove(person);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult PersonelGetir(int id)
        {
            var prs = db.Personel.Find(id);
            return View("PersonelGetir", prs);
        }

        public ActionResult PersonelGuncelle(Personel p)
        {
            var prs = db.Personel.Find(p.Personel_ID);
            prs.Personel_Ad = p.Personel_Ad;
            prs.Personel_Soyad = p.Personel_Soyad;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}