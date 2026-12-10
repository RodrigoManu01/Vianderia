using Microsoft.AspNetCore.Mvc;
using TiendaViveres.DTOs;
using TiendaViveres.Services.Interfaces;

namespace TiendaViveres.Controllers
{
    public class CategoriaController(ICategoriaService service) : Controller
    {
        private readonly ICategoriaService _service = service;

        public async Task<IActionResult> Index()
        {
            var categorias = await _service.GetAllAsync();
            return View(categorias);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();
            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaDTO dto)
        {
            if (id != dto.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(dto);

            var actualizada = await _service.UpdateAsync(id, dto);
            if (actualizada == null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();
            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eliminado = await _service.DeleteAsync(id);
            if (!eliminado)
            {
                TempData["Error"] = "No se puede eliminar, tiene productos asociados";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
