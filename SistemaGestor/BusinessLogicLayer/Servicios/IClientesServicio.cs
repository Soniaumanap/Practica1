using BusinessLogicLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Servicios
{
    public interface IClientesServicio
    {
        Task<CustomResponse<ClientesDto>> ObtenerClientePorIdAsync(int id);
        Task<CustomResponse<List<ClientesDto>>> ObtenerClientesAsync();
        Task<CustomResponse<ClientesDto>> AgregarClienteAsync(ClientesDto clienteDto);
        Task<CustomResponse<ClientesDto>> ActualizarClienteAsync(ClientesDto clienteDto);
        Task<CustomResponse<ClientesDto>> EliminarClienteAsync(int id);
    }

}
