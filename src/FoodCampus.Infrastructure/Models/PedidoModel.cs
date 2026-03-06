namespace FoodCampus.Infrastructure.Models;

public class PedidoModel
{
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaHora { get; set; }
    public decimal CostoEnvio { get; set; }
}
