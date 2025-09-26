namespace MitologiaEjercicio.Models.ViewModels
{
    public class CivilizacionesViewModel
    {

        public IEnumerable<Civilizacion> ListaCivilizacion { get; set; } = null!;
       
    }

    public class Civilizacion
    {

        public string Nombre { get; set; } = null!;

        public int? PeriodoInicio { get; set; }

        public int? PeriodoFin { get; set; }

        public string Periodo { get; set; } = string.Empty;

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }
    }
}
