using System.ComponentModel.DataAnnotations;

namespace TiendaViveres.Models
{
    public class Categoria
    {
    }
}
using System.ComponentModel.DataAnnotations;

namespace TiendaViveres.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
