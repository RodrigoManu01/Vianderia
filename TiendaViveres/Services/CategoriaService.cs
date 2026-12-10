
using AutoMapper;
using TiendaViveres.DTOs;
using TiendaViveres.Models;
using TiendaViveres.Repositories.Interfaces;
using TiendaViveres.Services.Interfaces;

namespace TiendaViveres.Services
{
    public class CategoriaService(ICategoriaRepository repository, IMapper mapper) : ICategoriaService
    {
        private readonly ICategoriaRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<CategoriaDTO>> GetAllAsync()
        {
            var categorias = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);
        }

        public async Task<CategoriaDTO?> GetByIdAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            return categoria == null ? null : _mapper.Map<CategoriaDTO>(categoria);
        }

        public async Task<CategoriaDTO> CreateAsync(CategoriaDTO categoriaDTO)
        {
            var categoria = _mapper.Map<Categoria>(categoriaDTO);
            var creada = await _repository.AddAsync(categoria);
            return _mapper.Map<CategoriaDTO>(creada);
        }

        public async Task<CategoriaDTO?> UpdateAsync(int id, CategoriaDTO categoriaDTO)
        {
            var categoria = _mapper.Map<Categoria>(categoriaDTO);
            var actualizada = await _repository.UpdateAsync(id, categoria);
            return actualizada == null ? null : _mapper.Map<CategoriaDTO>(actualizada);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
