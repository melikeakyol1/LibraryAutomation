using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace Library.Controllers
{
    public class KategoriController : Controller
    {
        // GET: Kategori
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index()
        {
            var degerler = db.Kategori.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View(); // sadece formu gösterecek
        }

        [HttpPost]
        public ActionResult KategoriEkle(Kategori p)
        {
            db.Kategori.Add(p);
            db.SaveChanges();
            return View();
        }
        public ActionResult KategoriSil(int id)
        {
            var kategori = db.Kategori.Find(id);
            db.Kategori.Remove(kategori);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult KategoriGetir(int id)
        {
            var ktg = db.Kategori.Find(id);
            return View("KategoriGetir", ktg);
        }
        public ActionResult KategoriGuncelle(Kategori p)
        {
            var ktg = db.Kategori.Find(p.Kategori_ID);
            ktg.Kategori_Tür = p.Kategori_Tür;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
    