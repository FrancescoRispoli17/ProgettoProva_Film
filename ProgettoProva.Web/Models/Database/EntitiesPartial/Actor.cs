using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.Database
{
    public partial class Actor
    {
        public bool isLowerThan10 => ActorId < 10;
    }
}