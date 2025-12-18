using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Library.Models.Entity;
namespace MvcKutuphane.Controllers
{
    public class PanelimController : Controller
    {
        // GET: Panelim

        LibraryAutomationEntities db = new LibraryAutomationEntities();
        
        public ActionResult Index()
        {
            var uyemail = (string)Session["Mail"];
            var degerler = db.Üye.FirstOrDefault(z => z.Üye_Mail == uyemail);
            return View(degerler);
        }
        [HttpPost]
        public ActionResult Index2(Üye p)
        {
            var kullanici = (string)Session["Mail"];
            var uye = db.Üye.FirstOrDefault(x => x.Üye_Mail == kullanici);
            uye.Şifre = p.Şifre;
            uye.Üye_Ad = p.Üye_Ad;
            uye.Üye_Mail = p.Üye_Mail;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Kitaplarim()
        {
            var kullanici = (string)Session["Mail"];
            var id = db.Üye.Where(x => x.Üye_Mail == kullanici.ToString()).Select(z => z.Üye_ID).FirstOrDefault();
            var degerler = db.Ödünç.Where(x => x.Üye_ID == id).ToList();
            return View(degerler);
        }
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("GirisYap", "Login");
        }


    }
}