using FoodCampus.Domain.Entities;

namespace FoodCampus.Domain.Extensions;

public static class RestauranteExtensions
{
    public static bool EstaAbierto(this Restaurante restaurante)
    {
        var horaActual = TimeOnly.FromDateTime(DateTime.Now);

        if (restaurante.HorarioApertura < restaurante.HorarioCierre)
        {
            return horaActual >= restaurante.HorarioApertura && horaActual <= restaurante.HorarioCierre;
        }

        // Caso para horarios que cruzan la medianoche (ej: 22:00 a 02:00)
        return horaActual >= restaurante.HorarioApertura || horaActual <= restaurante.HorarioCierre;
    }
}
