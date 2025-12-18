using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Siniflarim;
using Library.Models.Entity;
namespace Library.Controllers
{
    public class vitrinController : Controller
    {
        // GET: vitrin
        LibraryAutomationEntities db = new LibraryAutomationEntities();

        [HttpGet]
        public ActionResult Index()
        {
            Class1 cs = new Class1();
            cs.Deger1 = db.Kitap.ToList();
            //var degerler = db.TBLKITAP.ToList();
            return View(cs);
        }
        [HttpPost]
        public ActionResult Index(ILETISIM t)
        {
            db.ILETISIM.Add(t);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}