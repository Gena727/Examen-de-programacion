using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class PlatilloMapper
{
    public static Platillo ToEntity(PlatilloModel model)
    {
        return new Platillo
        {
            Id = model.Id,
            RestauranteId = model.RestauranteId,
            Nombre = model.Nombre,
            Precio = model.Precio,
            Disponible = model.Disponible
        };
    }

    public static PlatilloModel ToModel(Platillo entity)
    {
        return new PlatilloModel
        {
            Id = entity.Id,
            RestauranteId = entity.RestauranteId,
            Nombre = entity.Nombre,
            Precio = entity.Precio,
            Disponible = entity.Disponible
        };
    }
}
