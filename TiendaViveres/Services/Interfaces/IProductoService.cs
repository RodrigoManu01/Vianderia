using TiendaViveres.DTOs;

namespace TiendaViveres.Services.Interfaces
{
    public class IProductoService
    {
    }
}
using TiendaViveres.DTOs;

namespace TiendaViveres.Services.Interfaces
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> GetAllAsync();
        Task<ProductoDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ProductoDTO>> GetByCategoriaIdAsync(int categoriaId);
        Task<ProductoDTO> CreateAsync(ProductoDTO productoDTO);
        Task<ProductoDTO?> UpdateAsync(int id, ProductoDTO productoDTO);
        Task<bool> DeleteAsync(int id);
    }
}
