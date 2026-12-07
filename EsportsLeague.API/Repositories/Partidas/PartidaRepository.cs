namespace Repositories;

using Models;
using Microsoft.Data.SqlClient;

public class PartidaRepository : IPartidaRepository
{
    private readonly string _connectionString;

    public PartidaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Partida>> GetAllAsync()
    {
        var partidas = new List<Partida>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Presencial, FechaInicio, FechaFin, NumeroJugadores, NumeroRondas, PuntosLocal, PuntosVisitante, Finalizada, TorneoId, EquipoLocalId, EquipoVisitanteId
                FROM dbo.Partidas";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var partida = new Partida
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Presencial = reader.GetBoolean(2),
                        FechaInicio = reader.GetDateTime(3),
                        FechaFin = reader.GetDateTime(4),
                        NumeroJugadores = reader.GetInt32(5),
                        NumeroRondas = reader.GetInt32(6),
                        PuntosLocal = reader.GetInt32(7),
                        PuntosVisitante = reader.GetInt32(8),
                        Finalizada = reader.GetBoolean(9),
                        TorneoId = reader.GetInt32(10),
                        EquipoLocalId = reader.GetInt32(11),
                        EquipoVisitanteId = reader.GetInt32(12)
                    };

                    partidas.Add(partida);
                }
            }
        }

        return partidas;
    }

    public async Task<Partida?> GetByIdAsync(int id)
    {
        Partida? partida = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Presencial, FechaInicio, FechaFin, NumeroJugadores, NumeroRondas, PuntosLocal, PuntosVisitante, Finalizada, TorneoId, EquipoLocalId, EquipoVisitanteId
                FROM dbo.Partidas
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        partida = new Partida
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Presencial = reader.GetBoolean(2),
                            FechaInicio = reader.GetDateTime(3),
                            FechaFin = reader.GetDateTime(4),
                            NumeroJugadores = reader.GetInt32(5),
                            NumeroRondas = reader.GetInt32(6),
                            PuntosLocal = reader.GetInt32(7),
                            PuntosVisitante = reader.GetInt32(8),
                            Finalizada = reader.GetBoolean(9),
                            TorneoId = reader.GetInt32(10),
                            EquipoLocalId = reader.GetInt32(11),
                            EquipoVisitanteId = reader.GetInt32(12)
                        };
                    }
                }
            }
        }

        return partida;
    }

    public async Task AddAsync(Partida partida)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                INSERT INTO dbo.Partidas (Nombre, Presencial, FechaInicio, FechaFin, NumeroJugadores, NumeroRondas, PuntosLocal, PuntosVisitante, Finalizada, TorneoId, EquipoLocalId, EquipoVisitanteId)
                VALUES (@Nombre, @Presencial, @FechaInicio, @FechaFin, @NumeroJugadores, @NumeroRondas, @PuntosLocal, @PuntosVisitante, @Finalizada, @TorneoId, @EquipoLocalId, @EquipoVisitanteId)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", partida.Nombre);
                command.Parameters.AddWithValue("@Presencial", partida.Presencial);
                command.Parameters.AddWithValue("@FechaInicio", partida.FechaInicio);
                command.Parameters.AddWithValue("@FechaFin", partida.FechaFin);
                command.Parameters.AddWithValue("@NumeroJugadores", partida.NumeroJugadores);
                command.Parameters.AddWithValue("@NumeroRondas", partida.NumeroRondas);
                command.Parameters.AddWithValue("@PuntosLocal", partida.PuntosLocal);
                command.Parameters.AddWithValue("@PuntosVisitante", partida.PuntosVisitante);
                command.Parameters.AddWithValue("@Finalizada", partida.Finalizada);
                command.Parameters.AddWithValue("@TorneoId", partida.TorneoId);
                command.Parameters.AddWithValue("@EquipoLocalId", partida.EquipoLocalId);
                command.Parameters.AddWithValue("@EquipoVisitanteId", partida.EquipoVisitanteId);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> UpdateAsync(Partida partida)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                UPDATE dbo.Partidas
                SET Nombre = @Nombre,
                    Presencial = @Presencial,
                    FechaInicio = @FechaInicio,
                    FechaFin = @FechaFin,
                    NumeroJugadores = @NumeroJugadores,
                    NumeroRondas = @NumeroRondas,
                    PuntosLocal = @PuntosLocal,
                    PuntosVisitante = @PuntosVisitante,
                    Finalizada = @Finalizada,
                    TorneoId = @TorneoId,
                    EquipoLocalId = @EquipoLocalId,
                    EquipoVisitanteId = @EquipoVisitanteId
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", partida.Id);
                command.Parameters.AddWithValue("@Nombre", partida.Nombre);
                command.Parameters.AddWithValue("@Presencial", partida.Presencial);
                command.Parameters.AddWithValue("@FechaInicio", partida.FechaInicio);
                command.Parameters.AddWithValue("@FechaFin", partida.FechaFin);
                command.Parameters.AddWithValue("@NumeroJugadores", partida.NumeroJugadores);
                command.Parameters.AddWithValue("@NumeroRondas", partida.NumeroRondas);
                command.Parameters.AddWithValue("@PuntosLocal", partida.PuntosLocal);
                command.Parameters.AddWithValue("@PuntosVisitante", partida.PuntosVisitante);
                command.Parameters.AddWithValue("@Finalizada", partida.Finalizada);
                command.Parameters.AddWithValue("@TorneoId", partida.TorneoId);
                command.Parameters.AddWithValue("@EquipoLocalId", partida.EquipoLocalId);
                command.Parameters.AddWithValue("@EquipoVisitanteId", partida.EquipoVisitanteId);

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

            string query = "DELETE FROM dbo.Partidas WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }
}
