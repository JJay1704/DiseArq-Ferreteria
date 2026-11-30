using Ferreteria.States;

namespace Ferreteria.ViewModels
{
    public class RequerimientoVM
    {
        public int IdRequerimiento { get; set; }

        public DateTime Fecha { get; set; }

        public int IdSede { get; set; }

        public string? SedeNombre { get; set; }

        public int Estado { get; set; } = (int)EstadoRequerimiento.Pendiente;

        public string EstadoNombre =>
            Enum.IsDefined(typeof(EstadoRequerimiento), Estado)
                ? ((EstadoRequerimiento)Estado).ToString()
                : string.Empty;

        public string? Observacion { get; set; }

        public List<DetalleRequerimientoVM> Lineas { get; set; }
            = Enumerable.Range(0, 5)
                .Select(_ => new DetalleRequerimientoVM())
                .ToList();
    }
}
