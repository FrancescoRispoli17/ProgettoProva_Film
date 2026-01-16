using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.WebPages;
using ProgettoProva.Web.Models.Home;

namespace ProgettoProva.Web.Controllers
{
    public class UserController : Controller
    {
       private static readonly char[] specialChars = new char[] { '$', '=', '_', '-' };
        // GET
        //il nome del metodo equilvale al nome della pagina html
        public ActionResult Index() //se uso questa viene usata la route /User
        {
            List<UserViewModel> users = new List<UserViewModel>()
            {
                new UserViewModel{FirstName = "paolo",LastName = "doe",Username = "paoloDoe",Password = "a"},
                new UserViewModel{FirstName = "b",LastName = "b",Username = "b",Password = "aaaaa"}
            };
            return View(users);
        }
        
        //quando viene caricara la pagina esegue una get
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult RegistrationComplete()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Register(UserViewModel input)
        {
            string errorMessage = CheckPasswordErrorMessage(input.Password);
            if(!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("Password", errorMessage);
            }

            if (ModelState.IsValid)
            {
                return  RedirectToAction("RegistrationComplete","User");
            }
            return View(input);
        }

        private bool[] checkPassword(string password)
        {
            
            bool[] bools = new bool[4];
            bool upper = false;
            bool lower = false;
            bool number = false;
            bool special = false;
            //controllo password
            foreach (var character in password)
            {
                if (char.IsUpper(character))
                {
                    upper = true;
                }

                if (char.IsLower(character))
                {
                    lower = true;
                    
                    
                }

                if (char.IsDigit(character))
                {
                    number = true;
                }

                foreach (var s in specialChars)
                {
                    if (character == s)
                    {
                        special = true;
                        break;
                    }
                }

                if (upper && lower && number && special)
                {
                    break;
                }
            }

            bools[0] = upper;
            bools[1] = lower;
            bools[2] = number;
            bools[3] = special;
            return bools;
        }

        private string CheckPasswordErrorMessage(string password)
        {
            bool[] passwordCheckResults = checkPassword(password);
            List<string> errorMessages = new List<string>();
            if (!passwordCheckResults[0])
            {
                errorMessages.Add(" un maiuscolo\n"); ;
            }
            if (!passwordCheckResults[1])
            {
                errorMessages.Add(" un minuscolo\n");
            }
            if (!passwordCheckResults[2])
            {
                errorMessages.Add(" un numero\n");
            }
            if (!passwordCheckResults[3])
            {
                errorMessages.Add("una tra "+string.Join("",specialChars));
            }
            string errorMessage = "";
            errorMessage = string.Join(",",errorMessages);
            if (errorMessages.Count > 0)
            {
                //int lastIndexOf = errorMessages.LastIndexOf(',');
                /*if (lastIndex != -1)
                {
                    
                }*/
                
            }
            return errorMessage;
        }
        
    }
}