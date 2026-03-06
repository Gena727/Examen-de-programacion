using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class ConsultarMenuDeRestaurante
{
    private readonly IPlatilloRepository _platilloRepository;

    public ConsultarMenuDeRestaurante(IPlatilloRepository platilloRepository)
    {
        _platilloRepository = platilloRepository;
    }

    public async Task<IEnumerable<Platillo>> Ejecutar(int restauranteId)
    {
        return await _platilloRepository.ObtenerPlatillosPorRestaurante(restauranteId);
    }
}
