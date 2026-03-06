using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class RegistrarPedido
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IDetallePedidoRepository _detallePedidoRepository;

    public RegistrarPedido(IPedidoRepository pedidoRepository, IDetallePedidoRepository detallePedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
        _detallePedidoRepository = detallePedidoRepository;
    }

    public async Task<int> Ejecutar(Pedido pedido, List<DetallePedido> detalles)
    {
        // En una implementación real, esto debería estar dentro de una transacción.
        // Dado el alcance actual de repositorios simples, lo haremos secuencialmente.
        var pedidoId = await _pedidoRepository.CrearPedido(pedido);

        foreach (var detalle in detalles)
        {
            detalle.IdPedido = pedidoId;
            await _detallePedidoRepository.AgregarDetallePedido(detalle);
        }

        return pedidoId;
    }
}
