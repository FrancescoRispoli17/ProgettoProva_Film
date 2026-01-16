using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProgettoProva.Web.Services
{
    public class AdoNetGenreService : IGenreService
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings
                    ["DefaultConnection"].ConnectionString;
        public async Task<List<SelectListItem>> getListGenre()
        {
            List<SelectListItem> items = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.OpenAsync();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT GenreId, [Name] from dbo.Genre";
                    command.CommandType = CommandType.Text;

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int genreIdPos = reader.GetOrdinal("GenreId");
                            int namePos = reader.GetOrdinal("Name");

                            do
                            {
                                SelectListItem item = new SelectListItem()
                                {
                                    Value = reader.GetInt16(genreIdPos).ToString(),
                                    Text = reader.GetString(namePos)
                                };

                                items.Add(item);

                            } while (reader.Read());

                        }
                    }
                }
            }
            return items;
        }
    }
}