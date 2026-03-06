using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class DetallePedidoMapper
{
    public static DetallePedido ToEntity(DetallePedidoModel model)
    {
        return new DetallePedido
        {
            IdDetalle = model.IdDetalle,
            IdPedido = model.IdPedido,
            IdPlatillo = model.IdPlatillo,
            Cantidad = model.Cantidad,
            Subtotal = model.Subtotal
        };
    }

    public static DetallePedidoModel ToModel(DetallePedido entity)
    {
        return new DetallePedidoModel
        {
            IdDetalle = entity.IdDetalle,
            IdPedido = entity.IdPedido,
            IdPlatillo = entity.IdPlatillo,
            Cantidad = entity.Cantidad,
            Subtotal = entity.Subtotal
        };
    }
}
