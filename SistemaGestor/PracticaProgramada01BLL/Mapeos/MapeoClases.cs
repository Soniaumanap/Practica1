using AutoMapper;
using PracticaProgramada01BLL.Dtos;
using PracticaProgramada01DAL.Entidades;

namespace PracticaProgramada01BLL.Mapeos
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<Cliente, ClienteDto>().ReverseMap();
            CreateMap<Telefono, TelefonoDto>().ReverseMap();
            CreateMap<Correo, CorreoDto>()
            .ForMember(dest => dest.Correo, opt => opt.MapFrom(src => src.Email))
            .ReverseMap()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Correo));

        }
    }
}
