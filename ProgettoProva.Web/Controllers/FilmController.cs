using ProgettoProva.Web.Models.Film;
using ProgettoProva.Web.Services;
using System.Collections.Generic;
using System.Web.Mvc;
using ProgettoProva.Web.Exceptions;
using System.Threading.Tasks;

namespace ProgettoProva.Web.Controllers
{
    public class FilmController : Controller
    {
        
        private readonly IFilmService filmService;
        private readonly IGenreService genreService;

        public FilmController()
        {
            //filmService = new AdoNetFilmService();
            //genreService = new AdoNetGenreService();
            filmService = new EFFilmService();
            genreService = new EFGenreService();
        }
        public ActionResult Index()
        {
            List<FilmDataGridItemViewModel> films = filmService.GetFilms();
            return  View(films);
        }

        public async Task<ActionResult> RegisterFilm()
        {
            List<SelectListItem> items=await genreService.getListGenre();
            ViewData["GenreListItems"] = items;
            var film = new FilmViewModel()
            {
                

            };
            return View(film);
        }
        [HttpPost]
        public async Task<ActionResult> RegisterFilm(FilmViewModel film)
        {
            List<SelectListItem> items = await genreService.getListGenre();
            ViewData["GenreListItems"] = items;
            filmService.AddFilm(film);
            return View(film);
        }





        [HttpGet]
        public ActionResult EditFilm(int Id)
        {
            ViewData["GenreListItems"] = genreService.getListGenre();
            try
            {
                return View(filmService.GetFilmById(Id));

            }
            catch(ResourceNotFoundException) 
            {
                return View("NotFound");
            }

        }
        [HttpPost]
        public ActionResult EditFilm(int id,FilmViewModel film)
        {
            if (!ModelState.IsValid)
            {
                ViewData["GenreListItems"] = genreService.getListGenre();
                return View(film);
            }
            filmService.UpdateFilm(id,film);
            return RedirectToAction("Index");
        }
    }
}