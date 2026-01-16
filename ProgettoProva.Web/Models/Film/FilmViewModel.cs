using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProgettoProva.Web.Models.Film
{
    public class FilmViewModel
    {
        [Required]
        public string Title  { get; set; }
        
        [Required]
        public byte GenreId { get; set; }
        
        [Required]
        public DateTime? ReleaseDate { get; set; }
        
        [Required]
        public string Director { get; set; }
        
        public string Producer { get; set; }
        
        
        public List<string> Cast { get; set; } = new List<string>();

    }
}