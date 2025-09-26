namespace MitologiaEjercicio.Models.ViewModels
{
    public class DiosesViewModel
    {
        public IEnumerable<string> ListaCivilaciones { get; set; } = null!;

        public string CivilizacionSeleccionada {  get; set; } = string.Empty;

        public IEnumerable<DiosesModel> ListaDioses { get; set; } = null!;

    }


    public class DiosesModel
    {
        public int Id { get; set; }

        public string NombreLocal { get; set; } = null!;
        public string NombreGeneral { get; set; } = null!;

        public string? Civilizacion { get; set; }
        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }
    }


}
