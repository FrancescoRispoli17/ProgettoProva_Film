using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Models
{
    public class FilmdDataGridItemViewModel
    {
        public int FilmId { get; set; }
        public string Title { get; set; }
        public System.DateTime ReleaseDate { get; set; }
        public string Director { get; set; }
        public string Producer { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string Genre { get; set; }

        public List<string> Cast { get; set; } = new List<string>();
    }
}
