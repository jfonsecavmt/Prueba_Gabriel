using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos
{
    public partial class PeliculaSala
    {
        public int Id { get; set; }
        public int? IdPelicula { get; set; }
        public int? IdSala {  get; set; }

        public DateTime FechaPublicacion { get; set; }
        public DateTime FechaFin { get; set; }

        public virtual Pelicula? IdPeliculaNavigation { get; set; }
        public virtual SalaCine? IdSalaNavigation {get; set; }


    }
}
