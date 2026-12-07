namespace Repositories; 

using Models; 
public interface IEquipoRepository
{
    Task<List<Equipo>> GetAllAsync(); 
    Task<Equipo?> GetByIdAsync(int id); 
    Task AddAsync(Equipo equipo); 
    Task<bool> UpdateAsync(Equipo equipo); 
    Task<bool> DeleteAsync(int id); 
}