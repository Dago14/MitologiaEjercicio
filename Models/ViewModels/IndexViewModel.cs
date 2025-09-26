namespace MitologiaEjercicio.Models.ViewModels
{
    public class IndexViewModel
    {

        public IEnumerable<Informacion> Civilizaciones { get; set; } = null!;

     
    }

    public class Informacion
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
    }


}
