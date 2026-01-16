using System.ComponentModel.DataAnnotations;

namespace ProgettoProva.Web.Models.Home
{
    public class UserViewModel
    {
        
        [Required(ErrorMessage = "Nome mancante")]
        [RegularExpression("^([A-Za-z\\- ]+)$",ErrorMessage = "nome può contenere lettere spazi e trattini")]
        [MinLength(2, ErrorMessage = "nome troppo corto minimo 2")]
        public string FirstName { get; set; }
        
        [RegularExpression("^([A-Za-z\\- ]+)$",ErrorMessage = "cognome può contenere lettere spazi e trattini")]
        [Required(ErrorMessage = "cognome mancante")]
        public string LastName { get; set; }
        
        [Required(ErrorMessage = "username mancante")]
        [RegularExpression("^([A-Za-z]+)$",ErrorMessage = "california")]
        public string Username { get; set; }
        
        [Required(ErrorMessage = "password mancante")]
        [MinLength(8, ErrorMessage = "password troppo corto minimo 8")]
        public string Password { get; set; }
    }
}