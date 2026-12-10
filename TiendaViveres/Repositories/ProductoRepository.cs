
using Microsoft.EntityFrameworkCore;
using TiendaViveres.Models;
using TiendaViveres.Repositories.Interfaces;

namespace TiendaViveres.Repositories
{
    public class ProductoRepository(AppDbContext context) : IProductoRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            return await _context.Productos.Include(p => p.Categoria).ToListAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Producto>> GetByCategoriaIdAsync(int categoriaId)
        {
            return await _context.Productos.Where(p => p.CategoriaId == categoriaId).Include(p => p.Categoria).ToListAsync();
        }

        public async Task<Producto> AddAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<Producto?> UpdateAsync(int id, Producto producto)
        {
            if (id != producto.Id) return null;
            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return false;
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
