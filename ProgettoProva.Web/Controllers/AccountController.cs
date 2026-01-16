using System.Web.Mvc;
using ProgettoProva.Web.Models.Home;

namespace ProgettoProva.Web.Controllers
{
    public class AccountController : Controller
    {
        // GET: Accout
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            var model = new LoginViewModel();

            return View(model);
        }
        
        [HttpPost]
        public ActionResult Login(LoginViewModel input)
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
                return RedirectToAction("Index","home");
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