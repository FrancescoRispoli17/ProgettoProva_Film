using ProgettoProva.Web.Models.Database;
using ProgettoProva.Web.Models.Film;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ProgettoProva.Web.Services
{
    public class EFFilmService: IFilmService
    {
        //public List<Film> GetFilmBySkipTake(int skip,int take)
        //{
        //    using(var db= new TestDatabaseDbContext())
        //    {
        //        db.Database.Log=(msg) =>Debug.WriteLine(msg);
        //        return db.Films.OrderBy(g=>g.FilmId).Skip(skip).Take(take).ToList();
        //    }
        //}
        public List<FilmDataGridItemViewModel> GetFilms()
        {
            Dictionary<int, FilmDataGridItemViewModel> films; 
            using (var db = new TestDatabaseDbContext())
                {
                    db.Database.Log=(msg) =>Debug.WriteLine(msg);

                    films = db.Films
                    .Select(f => new FilmDataGridItemViewModel()
                    {
                        FilmId = f.FilmId,
                        Title = f.Title,
                        ReleaseDate = f.ReleaseDate,
                        Director = f.Director,
                        Producer = f.Producer,
                        Genre = f.Genre.Name,
                    }).ToDictionary(f => f.FilmId);

                    var actors=db.Actors
                    .Select(a => new
                    {
                        a.FilmId,
                        a.Name
                    }).AsEnumerable();
                foreach(var actor in actors)
                {
                    if(films.TryGetValue(actor.FilmId, out var film))
                    {
                        film.Cast.Add(actor.Name);
                    }
                }

            }
            return films.Values.ToList();
        }

        public void AddFilm(FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Debug.WriteLine(msg);

                var newFilm = new Film()
                {
                    Title = film.Title,
                    ReleaseDate = film.ReleaseDate.Value,
                    Director = film.Director,
                    Producer = film.Producer,
                    GenreId = film.GenreId,
                    Actors=film.Cast.Select(actorName=>new Actor() { Name=actorName }).ToList()
                };
                foreach (string actor in film.Cast)
                {
                    newFilm.Actors.Add(new Actor() { Name= actor, CreationDate=DateTime.Now});
                }
                db.Films.Add(newFilm);

                db.SaveChanges();
            }
        }

        public void UpdateFilm(int filmId, FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Debug.WriteLine(msg);
                var existingFilm= db.Films.Include("Actors").FirstOrDefault(f=> f.FilmId==filmId);
                if (existingFilm!=null)
                {
                    existingFilm.Title = film.Title;
                    existingFilm.ReleaseDate = film.ReleaseDate.Value;
                    existingFilm.Director = film.Director;
                    existingFilm.Producer = film.Producer;
                    existingFilm.GenreId = film.GenreId;

                    db.Actors.RemoveRange(existingFilm.Actors);

                    foreach (string actor in film.Cast)
                    {
                        existingFilm.Actors.Add(new Actor() { Name = actor, CreationDate = DateTime.Now });
                    }
                }

                db.SaveChanges();
            }
        }

        public FilmViewModel GetFilmById(int filmId)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Debug.WriteLine(msg);
                var film = db.Films.Where(f => f.FilmId == filmId)
                    .Select(f => new FilmViewModel()
                    {
                        Title = f.Title,
                        ReleaseDate = f.ReleaseDate,
                        Director = f.Director,
                        Producer = f.Producer,
                        GenreId = f.GenreId,
                        Cast = f.Actors.Select(a => a.Name).ToList()
                    }).FirstOrDefault();
                return film;
            }
        }
    }
}
