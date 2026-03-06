namespace FoodCampus.Domain.Entities;

public class Restaurante
{
    public int Id { get; set; }

    public string Nombre
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del restaurante no puede estar vacío.");
            field = value;
        }
    }

    public string? Especialidad { get; set; }
    public TimeOnly HorarioApertura { get; set; }
    public TimeOnly HorarioCierre { get; set; }
}
