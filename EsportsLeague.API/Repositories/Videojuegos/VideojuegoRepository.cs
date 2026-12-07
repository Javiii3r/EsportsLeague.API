namespace Repositories;

using Models;
using Microsoft.Data.SqlClient;

public class VideojuegoRepository : IVideojuegoRepository
{
    private readonly string _connectionString;

    public VideojuegoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Videojuego>> GetAllAsync()
    {
        var videojuegos = new List<Videojuego>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Tematica, AnoLanzamiento, EsMultijugador, EsCompetitivo
                FROM dbo.Videojuegos";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var videojuego = new Videojuego
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Tematica = reader.GetString(2),
                        AnoLanzamiento = reader.GetInt32(3),
                        EsMultijugador = reader.GetBoolean(4),
                        EsCompetitivo = reader.GetBoolean(5)
                    };

                    videojuegos.Add(videojuego);
                }
            }
        }

        return videojuegos;
    }

    public async Task<Videojuego?> GetByIdAsync(int id)
    {
        Videojuego? videojuego = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Tematica, AnoLanzamiento, EsMultijugador, EsCompetitivo
                FROM dbo.Videojuegos
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        videojuego = new Videojuego
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Tematica = reader.GetString(2),
                            AnoLanzamiento = reader.GetInt32(3),
                            EsMultijugador = reader.GetBoolean(4),
                            EsCompetitivo = reader.GetBoolean(5)
                        };
                    }
                }
            }
        }

        return videojuego;
    }

    public async Task AddAsync(Videojuego videojuego)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                INSERT INTO dbo.Videojuegos (Nombre, Tematica, AnoLanzamiento, EsMultijugador, EsCompetitivo)
                VALUES (@Nombre, @Tematica, @AnoLanzamiento, @EsMultijugador, @EsCompetitivo)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", videojuego.Nombre);
                command.Parameters.AddWithValue("@Tematica", videojuego.Tematica);
                command.Parameters.AddWithValue("@AnoLanzamiento", videojuego.AnoLanzamiento);
                command.Parameters.AddWithValue("@EsMultijugador", videojuego.EsMultijugador);
                command.Parameters.AddWithValue("@EsCompetitivo", videojuego.EsCompetitivo);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> UpdateAsync(Videojuego videojuego)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                UPDATE dbo.Videojuegos
                SET Nombre = @Nombre,
                    Tematica = @Tematica,
                    AnoLanzamiento = @AnoLanzamiento,
                    EsMultijugador = @EsMultijugador,
                    EsCompetitivo = @EsCompetitivo
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", videojuego.Id);
                command.Parameters.AddWithValue("@Nombre", videojuego.Nombre);
                command.Parameters.AddWithValue("@Tematica", videojuego.Tematica);
                command.Parameters.AddWithValue("@AnoLanzamiento", videojuego.AnoLanzamiento);
                command.Parameters.AddWithValue("@EsMultijugador", videojuego.EsMultijugador);
                command.Parameters.AddWithValue("@EsCompetitivo", videojuego.EsCompetitivo);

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

            string query = "DELETE FROM dbo.Videojuegos WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }
}
