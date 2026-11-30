using StateMachine.Core;

namespace Ferreteria.States;

public sealed class RequerimientoStateMachineConfig
    : StateMachineConfig<EstadoRequerimiento>
{
    protected override void OnStatesCreating(
        StateBuilder<EstadoRequerimiento> builder)
    {
        builder.From(EstadoRequerimiento.Pendiente,
            EstadoRequerimiento.Atendido,
            EstadoRequerimiento.Anulado);
    }
}
