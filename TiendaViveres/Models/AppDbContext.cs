namespace TiendaViveres.Models
{
    public class AppDbContext
    {
    }
}
using Microsoft.EntityFrameworkCore;

namespace TiendaViveres.Models
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), DbContext
    {
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
    }
}
