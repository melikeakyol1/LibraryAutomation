using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace MvcKutuphane.Controllers
{
    public class KayitOlController : Controller
    {
        // GET: KayitOl
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        [HttpGet]
        public ActionResult Kayit()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Kayit(Üye p)
        {
            if (!ModelState.IsValid)
            {
                return View("Kayit");
            }
            db.Üye.Add(p);
            db.SaveChanges();
            return View();
        }
    }
}