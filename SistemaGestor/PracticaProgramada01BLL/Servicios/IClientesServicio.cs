using PracticaProgramada01BLL.Dtos;

namespace PracticaProgramada01BLL.Servicios
{
    public interface IClientesServicio
    {
        Task<CustomResponse<List<ClienteDto>>> ObtenerClientesAsync();
        Task<CustomResponse<ClienteDto>> ObtenerClientePorIdAsync(int id);
        Task<CustomResponse<ClienteDto>> AgregarClienteAsync(ClienteDto cliente);
        Task<CustomResponse<ClienteDto>> ActualizarClienteAsync(ClienteDto cliente);
        Task<CustomResponse<ClienteDto>> EliminarClienteAsync(int id);
    }
}
