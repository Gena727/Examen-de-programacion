using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodCampus.Infrastructure.Repositories;

public class DetallePedidoRepository : IDetallePedidoRepository
{
    private readonly string _connectionString;

    public DetallePedidoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    public async Task<int> AgregarDetallePedido(DetallePedido detalle)
    {
        var model = DetallePedidoMapper.ToModel(detalle);
        const string sql = @"INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) 
                           VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

        using var db = Connection;
        return await db.ExecuteScalarAsync<int>(sql, model);
    }
}
