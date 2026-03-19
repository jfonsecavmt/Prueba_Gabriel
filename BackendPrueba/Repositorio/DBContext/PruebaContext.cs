using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelos;
using Microsoft.EntityFrameworkCore;
namespace Repositorio.DBContext
{
    public class PruebaContext : DbContext
    {
        public PruebaContext(){}

        public PruebaContext(DbContextOptions<PruebaContext> options): base(options){}

        public virtual DbSet<Pelicula> Peliculas { get; set; }
        public virtual DbSet<SalaCine> SalaCines { get; set; }
        public virtual DbSet<PeliculaSala> Pelicula_SalaCines { get; set; }



    }
}
