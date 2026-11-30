using StateMachine.Core;

namespace Ferreteria.States;

public sealed class TrasladoStateMachineConfig
    : StateMachineConfig<EstadoTraslado>
{
    protected override void OnStatesCreating(
        StateBuilder<EstadoTraslado> builder)
    {
        builder.From(EstadoTraslado.Pendiente,
            EstadoTraslado.Autorizado,
            EstadoTraslado.Anulado);

        builder.From(EstadoTraslado.Autorizado,
            EstadoTraslado.Confirmado,
            EstadoTraslado.Anulado);
    }
}
