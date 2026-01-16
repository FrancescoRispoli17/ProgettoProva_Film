using EntityFrameworkConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Services
{
    public class FilmService
    {
        //public List<Film> GetFilmBySkipTake(int skip,int take)
        //{
        //    using(var db= new TestDatabaseDbContext())
        //    {
        //        db.Database.Log=(msg) =>Console.WriteLine(msg);
        //        return db.Films.OrderBy(g=>g.FilmId).Skip(skip).Take(take).ToList();
        //    }
        //}
        public List<FilmdDataGridItemViewModel> GetFilms()
        {
            Dictionary<int, FilmdDataGridItemViewModel> films; 
            using (var db = new TestDatabaseDbContext())
                {
                    db.Database.Log=(msg) =>Console.WriteLine(msg);

                    films = db.Films
                    .Select(f => new FilmdDataGridItemViewModel()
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

        public async Task AddFilm(FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);

                var newFilm = new Film()
                {
                    Title = film.Title,
                    ReleaseDate = film.ReleaseDate,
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

                await db.SaveChangesAsync();
            }
        }

        public void UpdateFilm(int filmId, FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);
                var existingFilm= db.Films.Include("Actors").FirstOrDefault(f=> f.FilmId==filmId);
                if (existingFilm!=null)
                {
                    existingFilm.Title = film.Title;
                    existingFilm.ReleaseDate = film.ReleaseDate;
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
                db.Database.Log = (msg) => Console.WriteLine(msg);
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
