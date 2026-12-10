
using AutoMapper;
using TiendaViveres.Models;
using TiendaViveres.DTOs;

namespace TiendaViveres.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();

            CreateMap<Producto, ProductoDTO>()
                .ForMember(dest => dest.NombreCategoria,
                           opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nombre : string.Empty))
                .ReverseMap();
        }
    }
}
