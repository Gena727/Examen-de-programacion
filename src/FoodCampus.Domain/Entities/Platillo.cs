namespace FoodCampus.Domain.Entities;

public class Platillo
{
    public int Id { get; set; }
    public int RestauranteId { get; set; }

    public string Nombre
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del platillo no puede estar vacío.");
            field = value;
        }
    }

    public decimal Precio
    {
        get => field;
        set
        {
            if (value <= 0)
                throw new ArgumentException("El precio del platillo debe ser mayor a 0.");
            field = value;
        }
    }

    public bool Disponible { get; set; } = true;
}
