using System.ComponentModel.DataAnnotations;

namespace ProgettoProva.Web.Models.Home
{
    public class AboutViewModel
    {
        
        public string Username { get; set; }
        
        public string Password { get; set; }
        public string errorMessage { get; set; }
    }
}