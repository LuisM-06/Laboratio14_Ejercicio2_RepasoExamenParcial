namespace Laboratio14_Ejercicio2_RepasoExamenParcial.Models
{
    public class Album
    {

        public string Titulo { get; set; } = string.Empty;

        public string Artista { get; set; } = string.Empty;

        public DateTime FechaPublicacion { get; set; }
         public List<Cancion> Canciones { get; set; } = new List<Cancion>();

    }
}
