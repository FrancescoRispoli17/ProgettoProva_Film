using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProgettoProva.Web.Services
{
    public interface IGenreService
    {
        Task<List<SelectListItem>> getListGenre();
    }
}