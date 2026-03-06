using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodCampus.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    public async Task<int> CrearPedido(Pedido pedido)
    {
        var model = PedidoMapper.ToModel(pedido);
        const string sql = @"INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) 
                           VALUES (@IdUsuario, @FechaHora, @CostoEnvio);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

        using var db = Connection;
        return await db.ExecuteScalarAsync<int>(sql, model);
    }

    public async Task<IEnumerable<Pedido>> ObtenerPedidosPorUsuario(int idUsuario)
    {
        const string sql = "SELECT * FROM Pedido WHERE IdUsuario = @IdUsuario";
        using var db = Connection;
        var models = await db.QueryAsync<PedidoModel>(sql, new { IdUsuario = idUsuario });
        return models.Select(PedidoMapper.ToEntity);
    }
}
