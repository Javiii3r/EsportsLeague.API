namespace Repositories;

using Models;
using Microsoft.Data.SqlClient;

public class JugadorRepository : IJugadorRepository
{
    private readonly string _connectionString;

    public JugadorRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Jugador>> GetAllAsync()
    {
        var jugadores = new List<Jugador>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Nick, Edad, Rol, Salario, EsTitular, EquipoId
                FROM dbo.Jugadores";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var jugador = new Jugador
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Nick = reader.GetString(2),
                        Edad = reader.GetInt32(3),
                        Rol = reader.GetString(4),
                        Salario = reader.GetDecimal(5),
                        EsTitular = reader.GetBoolean(6),
                        EquipoId = reader.GetInt32(7)
                    };

                    jugadores.Add(jugador);
                }
            }
        }

        return jugadores;
    }

    public async Task<Jugador?> GetByIdAsync(int id)
    {
        Jugador? jugador = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT Id, Nombre, Nick, Edad, Rol, Salario, EsTitular, EquipoId
                FROM dbo.Jugadores
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        jugador = new Jugador
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Nick = reader.GetString(2),
                            Edad = reader.GetInt32(3),
                            Rol = reader.GetString(4),
                            Salario = reader.GetDecimal(5),
                            EsTitular = reader.GetBoolean(6),
                            EquipoId = reader.GetInt32(7)
                        };
                    }
                }
            }
        }

        return jugador;
    }

    public async Task AddAsync(Jugador jugador)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                INSERT INTO dbo.Jugadores (Nombre, Nick, Edad, Rol, Salario, EsTitular, EquipoId)
                VALUES (@Nombre, @Nick, @Edad, @Rol, @Salario, @EsTitular, @EquipoId)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                command.Parameters.AddWithValue("@Nick", jugador.Nick);
                command.Parameters.AddWithValue("@Edad", jugador.Edad);
                command.Parameters.AddWithValue("@Rol", jugador.Rol);
                command.Parameters.AddWithValue("@Salario", jugador.Salario);
                command.Parameters.AddWithValue("@EsTitular", jugador.EsTitular);
                command.Parameters.AddWithValue("@EquipoId", jugador.EquipoId);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> UpdateAsync(Jugador jugador)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                UPDATE dbo.Jugadores
                SET Nombre = @Nombre,
                    Nick = @Nick,
                    Edad = @Edad,
                    Rol = @Rol,
                    Salario = @Salario,
                    EsTitular = @EsTitular,
                    EquipoId = @EquipoId
                WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", jugador.Id);
                command.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                command.Parameters.AddWithValue("@Nick", jugador.Nick);
                command.Parameters.AddWithValue("@Edad", jugador.Edad);
                command.Parameters.AddWithValue("@Rol", jugador.Rol);
                command.Parameters.AddWithValue("@Salario", jugador.Salario);
                command.Parameters.AddWithValue("@EsTitular", jugador.EsTitular);
                command.Parameters.AddWithValue("@EquipoId", jugador.EquipoId);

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

            string query = "DELETE FROM dbo.Jugadores WHERE Id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
        }
    }
}
