using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodCampus.Infrastructure.Repositories;

public class PlatilloRepository : IPlatilloRepository
{
    private readonly string _connectionString;

    public PlatilloRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    public async Task<int> AgregarPlatillo(Platillo platillo)
    {
        var model = PlatilloMapper.ToModel(platillo);
        const string sql = @"INSERT INTO Platillo (RestauranteId, Nombre, Precio, Disponible) 
                           VALUES (@RestauranteId, @Nombre, @Precio, @Disponible);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

        using var db = Connection;
        return await db.ExecuteScalarAsync<int>(sql, model);
    }

    public async Task<IEnumerable<Platillo>> ObtenerPlatillosPorRestaurante(int restauranteId)
    {
        const string sql = "SELECT * FROM Platillo WHERE RestauranteId = @RestauranteId";
        using var db = Connection;
        var models = await db.QueryAsync<PlatilloModel>(sql, new { RestauranteId = restauranteId });
        return models.Select(PlatilloMapper.ToEntity);
    }
}
