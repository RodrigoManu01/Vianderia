using TiendaViveres.DTOs;

namespace TiendaViveres.Services.Interfaces
{
    public class ICategoriaService
    {
    }
}
using TiendaViveres.DTOs;

namespace TiendaViveres.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> GetAllAsync();
        Task<CategoriaDTO?> GetByIdAsync(int id);
        Task<CategoriaDTO> CreateAsync(CategoriaDTO categoriaDTO);
        Task<CategoriaDTO?> UpdateAsync(int id, CategoriaDTO categoriaDTO);
        Task<bool> DeleteAsync(int id);
    }
}
