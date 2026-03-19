using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos
{
    public partial class SalaCine
    {
        public int Id {  get; set; }
        public string? Nombre {  get; set; }
        public int Estado {  get; set; }

        public virtual ICollection<PeliculaSala> PeliculaSalaCines { get; set; } = new List<PeliculaSala>();


    }
}
