using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.Film
{
    /// <summary>
    ///     Represents a film with his title, release date, director and producer information
    /// </summary>
    public class FilmDto
    {
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Director { get; set; }
        public string Producer { get; set; }
    }
}