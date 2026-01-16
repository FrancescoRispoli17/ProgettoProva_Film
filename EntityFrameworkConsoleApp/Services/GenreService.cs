using EntityFrameworkConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EntityFrameworkConsoleApp.Services
{
    public class GenreService
    {
        public List<SelectListItem> GetGenreListItems()
        {
            using(var db =new TestDatabaseDbContext())
            {
                db.Database.Log=(msg)=>Console.WriteLine(msg);
                
                return db.Genres.Select(g=>new SelectListItem
                {
                    Value=g.Name,
                    Text=g.Name,
                }).ToList();
            }
        }
        public IEnumerable<SelectListItem> GetGenreEnumerable()
        {
            yield return new SelectListItem() { Value = "1", Text = "Azione" };
        }
    }
}
