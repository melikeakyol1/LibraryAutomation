using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
using PagedList;
using PagedList.Mvc;
namespace MvcKutuphane.Controllers
{
    public class UyeController : Controller
    {
        // GET: Uye
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index(int sayfa = 1)
        {
            //var degerler = db.TBLUYELER.ToList();
            var degerler = db.Üye.ToList().ToPagedList(sayfa, 3);
            return View(degerler);
        }
        [HttpGet]
        public ActionResult UyeEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UyeEkle(Üye p)
        {
            if (!ModelState.IsValid)
            {
                return View("UyeEkle");
            }
            db.Üye.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UyeSil(int id)
        {
            var uye = db.Üye.Find(id);
            db.Üye.Remove(uye);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UyeGetir(int id)
        {
            var uye = db.Üye.Find(id);
            return View("UyeGetir", uye);
        }
        [HttpPost]
        public ActionResult UyeGuncelle(Üye p)
        {
            var uye = db.Üye.Find(p.Üye_ID);
            uye.Üye_Ad = p.Üye_Ad;
            uye.Üye_Soyad = p.Üye_Soyad;
            uye.Üye_Mail = p.Üye_Mail;
            uye.Üye_Tel = p.Üye_Tel;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult UyeKitapGecmis(int id)
        {
            var ktpgcms = db.Ödünç.Where(x => x.Üye_ID == id).ToList();
            var uyekit = db.Üye.Where(y => y.Üye_ID == id).Select(z => z.Üye_Ad + " " + z.Üye_Soyad).FirstOrDefault();
            ViewBag.u1 = uyekit;
            return View(ktpgcms);
        }
    }
}