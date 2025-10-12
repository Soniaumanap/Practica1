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
        }
    }
}
