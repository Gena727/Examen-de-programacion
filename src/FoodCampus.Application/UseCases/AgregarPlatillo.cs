using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public class AgregarPlatillo
{
    private readonly IPlatilloRepository _platilloRepository;

    public AgregarPlatillo(IPlatilloRepository platilloRepository)
    {
        _platilloRepository = platilloRepository;
    }

    public async Task<int> Ejecutar(Platillo platillo)
    {
        return await _platilloRepository.AgregarPlatillo(platillo);
    }
}
