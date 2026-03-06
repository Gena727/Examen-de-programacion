namespace FoodCampus.Infrastructure.Models;

public class PlatilloModel
{
    public int Id { get; set; }
    public int RestauranteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
}
