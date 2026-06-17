namespace ProgramacionV.Models
{
    public class VehiculoViewModel
    {
        public int Id { get; set; }

        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string Patente { get; set; } = string.Empty;

        public int Anio { get; set; }

        public string Color { get; set; } = string.Empty;

        public string Estado { get; set; } = "Activo";

        public bool Borrado { get; set; }
    }
}
