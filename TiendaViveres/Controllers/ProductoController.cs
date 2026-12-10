using Microsoft.AspNetCore.Mvc;
using TiendaViveres.DTOs;
using TiendaViveres.Services.Interfaces;

namespace TiendaViveres.Controllers
{
    public class ProductoController(IProductoService productoService, ICategoriaService categoriaService) : Controller
    {
        private readonly IProductoService _productoService = productoService;
        private readonly ICategoriaService _categoriaService = categoriaService;

        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.GetAllAsync();
            return View(productos);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductoDTO dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = await _categoriaService.GetAllAsync();
                return View(dto);
            }

            await _productoService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _productoService.GetByIdAsync(id);
            if (producto == null)
                return NotFound();

            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductoDTO dto)
        {
            if (id != dto.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = await _categoriaService.GetAllAsync();
                return View(dto);
            }

            var actualizado = await _productoService.UpdateAsync(id, dto);
            if (actualizado == null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _productoService.GetByIdAsync(id);
            if (producto == null)
                return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

