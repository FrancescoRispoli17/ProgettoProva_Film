using ProgettoProva.Web.Exceptions;
using ProgettoProva.Web.Extensions.DataBase;
using ProgettoProva.Web.Models.Film;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace ProgettoProva.Web.Services
{
    public class AdoNetFilmService : IFilmService
    {
        //private const string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDatabase";
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings
            ["DefaultConnection"].ConnectionString;
        public List<FilmDataGridItemViewModel> GetFilms()
        {
            //List<FilmDataGridItemViewModel> films = new List<FilmDataGridItemViewModel>();
            Dictionary<int, FilmDataGridItemViewModel> films = new Dictionary<int, FilmDataGridItemViewModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        select FilmId,Title,ReleaseDate,Director,Producer,[Name]as Genre
                        from Film 
                        inner join Genre 
                        on Film.GenreId = Genre.GenreId";
                    command.CommandType = CommandType.Text;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int filmIdPos = reader.GetOrdinal("FilmId");
                            int titlePos = reader.GetOrdinal("Title");
                            int releaseDatePos = reader.GetOrdinal("ReleaseDate");
                            int directorPos = reader.GetOrdinal("Director");
                            int producerPos = reader.GetOrdinal("Producer");
                            int genrePos = reader.GetOrdinal("Genre");

                            do
                            {
                                FilmDataGridItemViewModel film = new FilmDataGridItemViewModel();
                                film.FilmId = reader.GetInt32(filmIdPos);
                                film.Title = reader.GetString(titlePos);
                                film.ReleaseDate = reader.GetDateTime(releaseDatePos);
                                film.Director = reader.GetString(directorPos);
                                film.Producer = !reader.IsDBNull(producerPos) ? reader.GetString(producerPos) : null;
                                film.Genre = reader.GetString(genrePos);
                                //films.Add(film);
                                films.Add(film.FilmId, film);
                            } while (reader.Read());

                        }
                    }


                }
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT FilmId, [Name] FROM Actor ";
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int filmIdPos = reader.GetOrdinal("FilmID");
                            int namePos = reader.GetOrdinal("Name");
                            do
                            {
                                int filmId = reader.GetInt32(filmIdPos);
                                string name = reader.GetString(namePos);

                                if (films.TryGetValue(filmId, out FilmDataGridItemViewModel film))
                                {
                                    film.Cast.Add(name);
                                }

                                //FilmDataGridItemViewModel film = films.FirstOrDefault(f=>f.FilmId==filmId);
                                //film.Cast.Add(name);

                                //foreach (FilmDataGridItemViewModel film in films) 
                                //{
                                //    film.Cast.Add(name);
                                //    break;
                                //}

                            } while (reader.Read());

                        }
                    }

                }
            }

            return films.Values.ToList();
        }
        public void UpdateFilm(int id,FilmViewModel film)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {

                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "UPDATE Film SET Title=@Title,ReleaseDate=@ReleaseDate,Director=@Director,Producer=@Producer,GenreId=@GenreId WHERE FilmId=@FilmId";
                        command.Transaction = transaction;
                        command.Parameters.BindParameters(film, new string[] { nameof(film.Cast) });
                        command.Parameters.AddWithValue("FilmId", id);

                        int affectedRows = command.ExecuteNonQuery();
                        if (affectedRows == 0)
                            throw new ResourceNotFoundException("Film non trovato");
                    }
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "DELETE From Actor WHERE FilmId=@FilmId";
                        command.Transaction = transaction;
                        command.Parameters.AddWithValue("FilmId", id);
                        command.ExecuteNonQuery();
                    }
                    if (film.Cast.Count > 0)
                    {

                        using (SqlCommand command = connection.CreateCommand())
                        {
                            command.CommandText = "INSERT Actor(FilmId,[Name]) Values (@FilmId,@Name)";
                            command.Transaction = transaction;
                            foreach (string actorName in film.Cast)
                            {
                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("Name", actorName);
                                command.Parameters.AddWithValue("FilmId", id);
                            }

                            command.ExecuteNonQuery();
                        }
                    }
                }


            }
        }
        public void AddFilm(FilmViewModel film)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO Film ( Title, ReleaseDate, Producer, Director, GenreId )
                        OUTPUT inserted.FilmId
                        VALUES ( @Title , @ReleaseDate , @Producer , @Director, @GenreId)";
                    //command.Parameters.AddWithValue("Title",film.Title);
                    //command.Parameters.AddWithValue("ReleaseDate",film.ReleaseDate);
                    //command.Parameters.AddParameterWithValue("Director", film.Director);
                    //command.Parameters.AddWithValue("Director", film.Director);

                    //var record = new FilmDto()
                    //{
                    //    Title = film.Title,
                    //    ReleaseDate = film.ReleaseDate,
                    //    Director = film.Director,
                    //    Producer = film.Producer,
                    //};

                    //command.Parameters.BindParameters( new Dictionary<string, object>()
                    //{
                    //    //{ "Title",film.Title }, oppure sintassi sotto
                    //    ["Title"]=film.Title,
                    //    ["ReleaseDate"]=film.ReleaseDate,
                    //    ["Director"]= film.Director,
                    //    ["Producer"]=film.Producer
                    //});
                    command.Parameters.BindParameters(film, new string[] { "Cast", nameof(film.GenreId) });
                    int filmId = (int)command.ExecuteScalar(); //con l'output nella query sei sicuro restituisce sempre ciò che vuoi
                    for (int i = 0; i < film.Cast.Count; i++)
                    {
                        command.CommandText = @"
                            INSERT INTO Actor(FilmId,[Name])
                            Values (@FilmId,@Name)";

                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("FilmId", filmId);
                        command.Parameters.AddWithValue("Name", film.Cast[i]);
                        command.ExecuteNonQuery();
                    }
                }

            }

        }
        public FilmViewModel GetFilmById(int id)
        {
            FilmViewModel filmToReturn;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT TOP(1) Title,ReleaseDate,Director,Producer,GenreId FROM dbo.Film where FilmId= @FilmId";

                    command.Parameters.AddWithValue("FilmId", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {

                        if (!reader.Read())
                            throw new ResourceNotFoundException("Film non trovato");

                        int titlePos = reader.GetOrdinal("Title");
                        int releaseDatePos = reader.GetOrdinal("ReleaseDate");
                        int directorPos = reader.GetOrdinal("Director");
                        int producerPos = reader.GetOrdinal("Producer");
                        int genrePos = reader.GetOrdinal("GenreId");

                        filmToReturn = new FilmViewModel()

                        {
                            Title = reader.GetString(titlePos),
                            ReleaseDate = reader.GetDateTime(releaseDatePos),
                            Director = reader.GetString(directorPos),
                            Producer = reader.GetString(producerPos) ?? null,
                            Cast = { },
                            GenreId = reader.GetByte(genrePos),
                        };

                    }

                }
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT [Name] Actor where FilmId=@FilmId";
                    command.Parameters.AddWithValue("FilmId", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            filmToReturn.Cast.Add(reader.GetString(0));
                        }

                    }
                    filmToReturn.Cast.Add("");
                }
            }
            return filmToReturn;
        }
    }
}