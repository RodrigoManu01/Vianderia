
using Microsoft.EntityFrameworkCore;
using TiendaViveres.Models;
using TiendaViveres.Repositories.Interfaces;

namespace TiendaViveres.Repositories
{
    public class CategoriaRepository(AppDbContext context) : ICategoriaRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task<Categoria> AddAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria?> UpdateAsync(int id, Categoria categoria)
        {
            if (id != categoria.Id) return null;
            _context.Entry(categoria).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return false;

            var tieneProductos = await _context.Productos.AnyAsync(p => p.CategoriaId == id);
            if (tieneProductos) return false;

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
