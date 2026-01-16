using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using ProgettoProva.Web.Models.Home;

namespace ProgettoProva.Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult About()
        {
            var model = new AboutViewModel();

            return View(model);
        }
        
        [HttpPost]
        public ActionResult About(AboutViewModel input)
        {
            if (input.Username != "dima")
            {
                ModelState.AddModelError("Username", "username non corretta");
            }

            if (input.Password != "dima")
            {
                ModelState.AddModelError("Password","password non corretta");
            }

            //se è tutto ok vengo portato all'index
            if (ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            return View(input);
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}