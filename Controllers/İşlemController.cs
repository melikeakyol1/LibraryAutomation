using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Library.Models.Entity;
namespace MvcKutuphane.Controllers
{
    public class islemController : Controller
    {
        // GET: islem
        LibraryAutomationEntities db = new LibraryAutomationEntities();
        public ActionResult Index()
        {
            var degerler = db.Ödünç.ToList();
            return View(degerler);
        }

    }
}