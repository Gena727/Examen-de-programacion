using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Interfaces;

public interface IRestauranteRepository
{
    Task<int> RegistrarRestaurante(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> ObtenerRestaurantes();
    Task<Restaurante?> ObtenerRestaurantePorId(int id);
}

public interface IPlatilloRepository
{
    Task<int> AgregarPlatillo(Platillo platillo);
    Task<IEnumerable<Platillo>> ObtenerPlatillosPorRestaurante(int restauranteId);
}

public interface IPedidoRepository
{
    Task<int> CrearPedido(Pedido pedido);
    Task<IEnumerable<Pedido>> ObtenerPedidosPorUsuario(int idUsuario);
}

public interface IDetallePedidoRepository
{
    Task<int> AgregarDetallePedido(DetallePedido detalle);
}
