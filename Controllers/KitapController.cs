using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace Library.Controllers
{
    public class KitapController : Controller
    {
        // GET: Kitap
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index(string p)
        {
            var kitaplar = from k in db.Kitap select k;
            if (!string.IsNullOrEmpty(p))
            {
                kitaplar = kitaplar.Where(m => m.Kitap_Ad.Contains(p));
            }
            // var kitaplar = db.TBLKITAP.ToList();
            return View(kitaplar.ToList());
        }
        [HttpGet]
       
        public ActionResult KitapEkle()
        {
            List<SelectListItem> deger1 = (from i in db.Kategori.ToList()
                                           select new SelectListItem
                                           {
                                               Text = i.Kategori_Tür,
                                               Value = i.Kategori_ID.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            List<SelectListItem> deger2 = (from i in db.Yazar.ToList()
                                           select new SelectListItem
                                           {
                                               Text = i.Yazar1 ,
                                               Value = i.Yazar_ID.ToString()
                                           }).ToList();
            ViewBag.dgr2 = deger2;


            return View();
        }
        [HttpPost]
        public ActionResult KitapEkle(Kitap p)
        {
            var ktg = db.Kategori.Where(k => k.Kategori_ID == p.Kategori_ID).FirstOrDefault();
            var yzr = db.Yazar.Where(y => y.Yazar_ID == p.Yazar_ID).FirstOrDefault();
            p.Kategori = ktg;
            p.Yazar = yzr;
            db.Kitap.Add(p);
            db.SaveChanges();
            return RedirectToAction("Index");

            return View();
        }
        public ActionResult KitapSil(int id)
        {
            var kitap = db.Kitap.Find(id);
            db.Kitap.Remove(kitap);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult KitapGetir(int id)
        {
            var ktp = db.Kitap.Find(id);
            List<SelectListItem> deger1 = (from i in db.Kategori.ToList()
                                           select new SelectListItem
                                           {
                                               Text = i.Kategori_Tür,
                                               Value = i.Kategori_ID.ToString()
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            List<SelectListItem> deger2 = (from i in db.Yazar.ToList()
                                           select new SelectListItem
                                           {
                                               Text = i.Yazar1 ,
                                               Value = i.Yazar_ID.ToString()
                                           }).ToList();
            ViewBag.dgr2 = deger2;

            return View("KitapGetir", ktp);
        }
        public ActionResult KitapGuncelle(Kitap p)
        {
            var kitap = db.Kitap.Find(p.Kitap_ISBN);
            kitap.Kitap_Ad = p.Kitap_Ad;
            kitap.Yayın_Tarihi = p.Yayın_Tarihi;
            kitap.Sayfa_Sayısı = p.Sayfa_Sayısı;
            kitap.Yayınevi_ID = p.Yayınevi_ID;
            kitap.Raf = p.Raf;
            var ktg = db.Kategori.Where(k => k.Kategori_ID == p.Kategori_ID).FirstOrDefault();
            var yzr = db.Yazar.Where(y => y.Yazar_ID == p.Yazar_ID).FirstOrDefault();
            kitap.Kategori_ID = ktg.Kategori_ID;
            kitap.Yazar_ID = yzr.Yazar_ID;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
    

