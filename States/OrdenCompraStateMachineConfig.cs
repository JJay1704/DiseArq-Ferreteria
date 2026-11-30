using StateMachine.Core;

namespace Ferreteria.States;

public sealed class OrdenCompraStateMachineConfig
    : StateMachineConfig<EstadoOrdenCompra>
{
    protected override void OnStatesCreating(
        StateBuilder<EstadoOrdenCompra> builder)
    {
        builder.From(EstadoOrdenCompra.Pendiente,
            EstadoOrdenCompra.EnCamino,
            EstadoOrdenCompra.Anulada);

        builder.From(EstadoOrdenCompra.EnCamino,
            EstadoOrdenCompra.Recibida,
            EstadoOrdenCompra.Anulada);
    }
}
