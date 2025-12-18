using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
using System.Web.Security;
namespace Library.Controllers
{
    public class LoginController : Controller
    {
        //1234
        // GET: Login
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult GirisYap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GirisYap(Üye p)
        {
            // Email veya şifre boşsa hata ver
            if (p == null || string.IsNullOrWhiteSpace(p.Üye_Mail) || string.IsNullOrWhiteSpace(p.Şifre))
            {
                ViewBag.Hata = "Lütfen e-posta ve şifre giriniz.";
                return View();
            }

            var bilgiler = db.Üye.FirstOrDefault(x => x.Üye_Mail == p.Üye_Mail && x.Şifre == p.Şifre);

            if (bilgiler == null)
            {
                ViewBag.Hata = "Hatalı e-posta veya şifre!";
                return View();
            }

            // Bilgiler null değilse artık güvenle oturum açabilirsin
            FormsAuthentication.SetAuthCookie(bilgiler.Üye_Mail, false);
            Session["Mail"] = bilgiler.Üye_Mail;
            return RedirectToAction("Index", "Panelim");
           
        }

    }
}