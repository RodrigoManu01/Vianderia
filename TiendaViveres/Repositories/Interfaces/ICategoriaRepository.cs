using TiendaViveres.Models;

namespace TiendaViveres.Repositories.Interfaces
{
    public class ICategoriaRepository
    {
    }
}
using TiendaViveres.Models;

namespace TiendaViveres.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task<Categoria> AddAsync(Categoria categoria);
        Task<Categoria?> UpdateAsync(int id, Categoria categoria);
        Task<bool> DeleteAsync(int id);
    }
}
