using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Mappers;
using FoodCampus.Infrastructure.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodCampus.Infrastructure.Repositories;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly string _connectionString;

    public RestauranteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    public async Task<int> RegistrarRestaurante(Restaurante restaurante)
    {
        var model = RestauranteMapper.ToModel(restaurante);
        const string sql = @"INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) 
                           VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
                           SELECT CAST(SCOPE_IDENTITY() as int);";
        
        using var db = Connection;
        return await db.ExecuteScalarAsync<int>(sql, model);
    }

    public async Task<IEnumerable<Restaurante>> ObtenerRestaurantes()
    {
        const string sql = "SELECT * FROM Restaurante";
        using var db = Connection;
        var models = await db.QueryAsync<RestauranteModel>(sql);
        return models.Select(RestauranteMapper.ToEntity);
    }

    public async Task<Restaurante?> ObtenerRestaurantePorId(int id)
    {
        const string sql = "SELECT * FROM Restaurante WHERE Id = @Id";
        using var db = Connection;
        var model = await db.QueryFirstOrDefaultAsync<RestauranteModel>(sql, new { Id = id });
        return model != null ? RestauranteMapper.ToEntity(model) : null;
    }
}
