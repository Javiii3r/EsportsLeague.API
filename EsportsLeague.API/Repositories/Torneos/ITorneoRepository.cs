namespace Repositories;

using Models;

public interface ITorneoRepository
{
    Task<List<Torneo>> GetAllAsync();
    Task<Torneo?> GetByIdAsync(int id);
    Task AddAsync(Torneo torneo);
    Task<bool> UpdateAsync(Torneo torneo);
    Task<bool> DeleteAsync(int id);
}
