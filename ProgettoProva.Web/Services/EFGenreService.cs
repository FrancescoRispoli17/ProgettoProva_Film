using ProgettoProva.Web.Models.Database;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProgettoProva.Web.Services
{
    public class EFGenreService:IGenreService
    {
        public async Task<List<SelectListItem>> getListGenre()
        {
            using(var db =new TestDatabaseDbContext())
            {
                db.Database.Log=(msg)=>Console.WriteLine(msg);
                
                return await db.Genres.Select(g=>new SelectListItem
                {
                    Value=g.Name,
                    Text=g.Name,
                }).ToListAsync();
            }
        }
        public IEnumerable<SelectListItem> GetGenreEnumerable()
        {
            yield return new SelectListItem() { Value = "1", Text = "Azione" };
        }
    }
}
