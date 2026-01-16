using ProgettoProva.Web.Models.Film;
using System.Collections.Generic;

namespace ProgettoProva.Web.Services
{
    public interface IFilmService
    {
        void AddFilm(FilmViewModel film);
        FilmViewModel GetFilmById(int id);
        List<FilmDataGridItemViewModel> GetFilms();
        void UpdateFilm(int id,FilmViewModel film);
    }
}