namespace Modelos
{
    public partial class Pelicula
    {
        public int Id {  get; set; }
        public string? Nombre { get; set; }
        public int Duracion {  get; set; }
        public string? FechaPublicacion { get; set; }
        public virtual ICollection<PeliculaSala> PeliculaSalaCines { get; set; } = new List<PeliculaSala>();



    }
}
