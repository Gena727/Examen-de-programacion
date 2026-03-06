using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class ConsultarPedidosPorUsuario
{
    private readonly IPedidoRepository _pedidoRepository;

    public ConsultarPedidosPorUsuario(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IEnumerable<Pedido>> Ejecutar(int idUsuario)
    {
        return await _pedidoRepository.ObtenerPedidosPorUsuario(idUsuario);
    }
}
