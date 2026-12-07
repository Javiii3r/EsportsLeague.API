namespace Repositories;

using Models;
using Microsoft.Data.SqlClient;

public class TorneoRepository : ITorneoRepository
{
    private readonly string _connectionString;

    public TorneoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Torneo>> GetAllAsync()
    {
        var torneos = new List<Torneo>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Localizacion, FechaInicio, FechaFin, Premio, EsPresencial, VideojuegoId
                FROM dbo.Torneos";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var torneo = new Torneo
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Localizacion = reader.GetString(2),
                        FechaInicio = reader.GetDateTime(3),
                        FechaFin = reader.GetDateTime(4),
                        Premio = reader.GetDecimal(5),
                        EsPresencial = reader.GetBoolean(6),
                        VideojuegoId = reader.GetInt32(7)
                    };

                    torneos.Add(torneo);
                }
            }
        }

        return torneos;
    }

    public async Task<Torneo?> GetByIdAsync(int id)
    {
        Torneo? torneo = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Localizacion, FechaInicio, FechaFin, Premio, EsPresencial, VideojuegoId
                FROM dbo.Torneos
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        torneo = new Torneo
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Localizacion = reader.GetString(2),
                            FechaInicio = reader.GetDateTime(3),
                            FechaFin = reader.GetDateTime(4),
                            Premio = reader.GetDecimal(5),
                            EsPresencial = reader.GetBoolean(6),
                            VideojuegoId = reader.GetInt32(7)
                        };
                    }
                }
            }
        }

        return torneo;
    }

    public async Task AddAsync(Torneo torneo)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                INSERT INTO dbo.Torneos (Nombre, Localizacion, FechaInicio, FechaFin, Premio, EsPresencial, VideojuegoId)
                VALUES (@Nombre, @Localizacion, @FechaInicio, @FechaFin, @Premio, @EsPresencial, @VideojuegoId)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", torneo.Nombre);
                command.Parameters.AddWithValue("@Localizacion", torneo.Localizacion);
                command.Parameters.AddWithValue("@FechaInicio", torneo.FechaInicio);
                command.Parameters.AddWithValue("@FechaFin", torneo.FechaFin);
                command.Parameters.AddWithValue("@Premio", torneo.Premio);
                command.Parameters.AddWithValue("@EsPresencial", torneo.EsPresencial);
                command.Parameters.AddWithValue("@VideojuegoId", torneo.VideojuegoId);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> UpdateAsync(Torneo torneo)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                UPDATE dbo.Torneos
                SET Nombre = @Nombre,
                    Localizacion = @Localizacion,
                    FechaInicio = @FechaInicio,
                    FechaFin = @FechaFin,
                    Premio = @Premio,
                    EsPresencial = @EsPresencial,
                    VideojuegoId = @VideojuegoId
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", torneo.Id);
                command.Parameters.AddWithValue("@Nombre", torneo.Nombre);
                command.Parameters.AddWithValue("@Localizacion", torneo.Localizacion);
                command.Parameters.AddWithValue("@FechaInicio", torneo.FechaInicio);
                command.Parameters.AddWithValue("@FechaFin", torneo.FechaFin);
                command.Parameters.AddWithValue("@Premio", torneo.Premio);
                command.Parameters.AddWithValue("@EsPresencial", torneo.EsPresencial);
                command.Parameters.AddWithValue("@VideojuegoId", torneo.VideojuegoId);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "DELETE FROM dbo.Torneos WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }
}
