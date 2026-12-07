namespace Repositories;

using Models;

public interface IVideojuegoRepository
{
    Task<List<Videojuego>> GetAllAsync();
    Task<Videojuego?> GetByIdAsync(int id);
    Task AddAsync(Videojuego videojuego);
    Task<bool> UpdateAsync(Videojuego videojuego);
    Task<bool> DeleteAsync(int id);
}
