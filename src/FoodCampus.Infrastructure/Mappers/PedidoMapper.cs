using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class PedidoMapper
{
    public static Pedido ToEntity(PedidoModel model)
    {
        return new Pedido
        {
            IdPedido = model.IdPedido,
            IdUsuario = model.IdUsuario,
            FechaHora = model.FechaHora,
            CostoEnvio = model.CostoEnvio
        };
    }

    public static PedidoModel ToModel(Pedido entity)
    {
        return new PedidoModel
        {
            IdPedido = entity.IdPedido,
            IdUsuario = entity.IdUsuario,
            FechaHora = entity.FechaHora,
            CostoEnvio = entity.CostoEnvio
        };
    }
}
