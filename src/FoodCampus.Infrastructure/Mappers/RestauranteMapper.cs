using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class RestauranteMapper
{
    public static Restaurante ToEntity(RestauranteModel model)
    {
        return new Restaurante
        {
            Id = model.Id,
            Nombre = model.Nombre,
            Especialidad = model.Especialidad,
            HorarioApertura = model.HorarioApertura.HasValue ? TimeOnly.FromTimeSpan(model.HorarioApertura.Value) : default,
            HorarioCierre = model.HorarioCierre.HasValue ? TimeOnly.FromTimeSpan(model.HorarioCierre.Value) : default
        };
    }

    public static RestauranteModel ToModel(Restaurante entity)
    {
        return new RestauranteModel
        {
            Id = entity.Id,
            Nombre = entity.Nombre,
            Especialidad = entity.Especialidad,
            HorarioApertura = entity.HorarioApertura.ToTimeSpan(),
            HorarioCierre = entity.HorarioCierre.ToTimeSpan()
        };
    }
}
