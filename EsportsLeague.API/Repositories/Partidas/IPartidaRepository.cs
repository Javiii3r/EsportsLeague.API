namespace Repositories;

using Models;

public interface IPartidaRepository
{
    Task<List<Partida>> GetAllAsync();
    Task<Partida?> GetByIdAsync(int id);
    Task AddAsync(Partida partida);
    Task<bool> UpdateAsync(Partida partida);
    Task<bool> DeleteAsync(int id);
}
