
using AutoMapper;
using TiendaViveres.DTOs;
using TiendaViveres.Models;
using TiendaViveres.Repositories.Interfaces;
using TiendaViveres.Services.Interfaces;

namespace TiendaViveres.Services
{
    public class ProductoService(IProductoRepository repository, IMapper mapper) : IProductoService
    {
        private readonly IProductoRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<ProductoDTO>> GetAllAsync()
        {
            var productos = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductoDTO>>(productos);
        }

        public async Task<ProductoDTO?> GetByIdAsync(int id)
        {
            var producto = await _repository.GetByIdAsync(id);
            return producto == null ? null : _mapper.Map<ProductoDTO>(producto);
        }

        public async Task<IEnumerable<ProductoDTO>> GetByCategoriaIdAsync(int categoriaId)
        {
            var productos = await _repository.GetByCategoriaIdAsync(categoriaId);
            return _mapper.Map<IEnumerable<ProductoDTO>>(productos);
        }

        public async Task<ProductoDTO> CreateAsync(ProductoDTO productoDTO)
        {
            var producto = _mapper.Map<Producto>(productoDTO);
            var creado = await _repository.AddAsync(producto);
            return _mapper.Map<ProductoDTO>(creado);
        }

        public async Task<ProductoDTO?> UpdateAsync(int id, ProductoDTO productoDTO)
        {
            var producto = _mapper.Map<Producto>(productoDTO);
            var actualizado = await _repository.UpdateAsync(id, producto);
            return actualizado == null ? null : _mapper.Map<ProductoDTO>(actualizado);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
