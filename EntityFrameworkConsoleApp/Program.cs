using EntityFrameworkConsoleApp.Models;
using EntityFrameworkConsoleApp.Services;
using System;
using System.Collections.Generic;

namespace EntityFrameworkConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var genreService = new GenreService();
            var filmService=new FilmService();

            //await filmService.AddFilm(new FilmViewModel()
            //{
            //    Title = "Title",
            //    ReleaseDate = new DateTime(2010,01,09),
            //    Director = "Tim Burton",
            //    Producer = "disney",
            //    GenreId = 1,
            //    Cast = new List<string> { "leo", "pattinson" }
            //});

            filmService.UpdateFilm(3, new FilmViewModel()
            {
                Title = "Edward",
                ReleaseDate = new DateTime(2010, 01, 09),
                Director = "Tim Burton",
                Producer = "disney",
                GenreId = 1,
                Cast = new List<string> { "leo", "Robert pattinson" }
            });

            //List<FilmdDataGridItemViewModel> films = filmService.GetFilms();


            //IEnumerable<SelectListItem> items=genreService.GetGenreEnumerable();
            //var ItemList=items.ToList();

           
        }
    }
}
