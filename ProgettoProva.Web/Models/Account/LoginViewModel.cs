using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProgettoProva.Web.Models.Home
{
    public class LoginViewModel
    {
        [DisplayName("il tuo usernaim")]
        //se non viene inserito niente e premo invio mi stampa questi errori
        [Required(ErrorMessage = " {0}manca il nome")] 
        
        public string Username { get; set; }
        [DisplayName("la tua passuord")]
        [Required(ErrorMessage = "{0} manca la password")]
        public string Password { get; set; }
        
    }
}