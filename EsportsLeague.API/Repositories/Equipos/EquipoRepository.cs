namespace Repositories;

using Models;
using Microsoft.Data.SqlClient;
public class EquipoRepository : IEquipoRepository
{
    private readonly string _connectionString;

    public EquipoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Equipo>> GetAllAsync()
    {
        var equipos = new List<Equipo>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, FechaCreacion, Presupuesto, PosicionClasificacion, Activo
                FROM Equipos";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var equipo = new Equipo
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        FechaCreacion = reader.GetDateTime(2),
                        Presupuesto = reader.GetDecimal(3),
                        PosicionClasificacion = reader.GetString(4),
                        Activo = reader.GetBoolean(5)
                    };

                    equipos.Add(equipo);
                }
            }
        }

        return equipos;
    }

    public async Task<Equipo?> GetByIdAsync(int id)
    {
        Equipo? equipo = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, FechaCreacion, Presupuesto, PosicionClasificacion, Activo
                FROM Equipos
                WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        equipo = new Equipo
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            FechaCreacion = reader.GetDateTime(2),
                            Presupuesto = reader.GetDecimal(3),
                            PosicionClasificacion = reader.GetString(4),
                            Activo = reader.GetBoolean(5)
                        };
                    }
                }
            }
        }

        return equipo;
    }

    public async Task AddAsync(Equipo equipo)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Equipos (Nombre, FechaCreacion, Presupuesto, PosicionClasificacion, Activo)
                VALUES (@Nombre, @FechaCreacion, @Presupuesto, @PosicionClasificacion, @Activo)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", equipo.Nombre);
                command.Parameters.AddWithValue("@FechaCreacion", equipo.FechaCreacion);
                command.Parameters.AddWithValue("@Presupuesto", equipo.Presupuesto);
                command.Parameters.AddWithValue("@PosicionClasificacion", equipo.PosicionClasificacion);
                command.Parameters.AddWithValue("@Activo", equipo.Activo);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
    
    public async Task<bool> UpdateAsync(Equipo equipo)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                UPDATE Equipos
                SET Nombre = @Nombre,
                    FechaCreacion = @FechaCreacion,
                    Presupuesto = @Presupuesto,
                    PosicionClasificacion = @PosicionClasificacion,
                    Activo = @Activo
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", equipo.Id);
                command.Parameters.AddWithValue("@Nombre", equipo.Nombre);
                command.Parameters.AddWithValue("@FechaCreacion", equipo.FechaCreacion);
                command.Parameters.AddWithValue("@Presupuesto", equipo.Presupuesto);
                command.Parameters.AddWithValue("@PosicionClasificacion", equipo.PosicionClasificacion);
                command.Parameters.AddWithValue("@Activo", equipo.Activo);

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

            string query = "DELETE FROM Equipos WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }
}