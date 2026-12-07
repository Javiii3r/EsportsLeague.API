namespace Repositories;

using Models;

public interface IJugadorRepository
{
    Task<List<Jugador>> GetAllAsync();
    Task<Jugador?> GetByIdAsync(int id);
    Task AddAsync(Jugador jugador);
    Task<bool> UpdateAsync(Jugador jugador);
    Task<bool> DeleteAsync(int id);
}
