using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class ConsultarRestaurantes
{
    private readonly IRestauranteRepository _restauranteRepository;

    public ConsultarRestaurantes(IRestauranteRepository restauranteRepository)
    {
        _restauranteRepository = restauranteRepository;
    }

    public async Task<IEnumerable<Restaurante>> Ejecutar()
    {
        return await _restauranteRepository.ObtenerRestaurantes();
    }
}
