using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class RegistrarRestaurante
{
    private readonly IRestauranteRepository _restauranteRepository;

    public RegistrarRestaurante(IRestauranteRepository restauranteRepository)
    {
        _restauranteRepository = restauranteRepository;
    }

    public async Task<int> Ejecutar(Restaurante restaurante)
    {
        return await _restauranteRepository.RegistrarRestaurante(restaurante);
    }
}
