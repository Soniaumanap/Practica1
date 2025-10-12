using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entidades;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessLogicLayer.Mapeos
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<Clientes, ClientesDto>();
            CreateMap <ClientesDto, Clientes>();
        }
    }
}
