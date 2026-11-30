using Ferreteria.States;

namespace Ferreteria.ViewModels
{
    public class TrasladoVM
    {
        public int IdTraslado { get; set; }

        public DateTime Fecha { get; set; }

        public int IdSedeOrigen { get; set; }

        public string? SedeOrigenNombre { get; set; }

        public int IdSedeDestino { get; set; }

        public string? SedeDestinoNombre { get; set; }

        public int Estado { get; set; } = (int)EstadoTraslado.Pendiente;

        public string EstadoNombre =>
            Enum.IsDefined(typeof(EstadoTraslado), Estado)
                ? ((EstadoTraslado)Estado).ToString()
                : string.Empty;

        public string? Observacion { get; set; }

        public List<DetalleTrasladoVM> Lineas { get; set; }
            = Enumerable.Range(0, 5)
                .Select(_ => new DetalleTrasladoVM())
                .ToList();
    }
}
