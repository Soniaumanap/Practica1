using AutoMapper;
using PracticaProgramada01BLL.Dtos;
using PracticaProgramada01DAL.Entidades;
using PracticaProgramada01DAL.Repositorios;

namespace PracticaProgramada01BLL.Servicios
{
    public class ClienteServicio : IClientesServicio
    {
        private readonly IClientesRepositorio _repo;
        private readonly IMapper _mapper;

        public ClienteServicio(IClientesRepositorio repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<CustomResponse<List<ClienteDto>>> ObtenerClientesAsync()
        {
            var datos = await _repo.ObtenerClientesAsync();
            return CustomResponse<List<ClienteDto>>.Ok(_mapper.Map<List<ClienteDto>>(datos));
        }

        public async Task<CustomResponse<ClienteDto>> ObtenerClientePorIdAsync(int id)
        {
            var c = await _repo.ObtenerClientePorIdAsync(id);
            if (c is null) return CustomResponse<ClienteDto>.Error("Cliente no encontrado");
            return CustomResponse<ClienteDto>.Ok(_mapper.Map<ClienteDto>(c));
        }

        public async Task<CustomResponse<ClienteDto>> AgregarClienteAsync(ClienteDto dto)
        {
            // (Ejemplo de validación de negocio)
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return CustomResponse<ClienteDto>.Error("El nombre es obligatorio");

            var ok = await _repo.AgregarClienteAsync(_mapper.Map<Cliente>(dto));
            return ok ? CustomResponse<ClienteDto>.Ok() :
                        CustomResponse<ClienteDto>.Error("No se pudo agregar el cliente");
        }

        public async Task<CustomResponse<ClienteDto>> ActualizarClienteAsync(ClienteDto dto)
        {
            var ok = await _repo.ActualizarClienteAsync(_mapper.Map<Cliente>(dto));
            return ok ? CustomResponse<ClienteDto>.Ok() :
                        CustomResponse<ClienteDto>.Error("No se pudo actualizar el cliente");
        }

        public async Task<CustomResponse<ClienteDto>> EliminarClienteAsync(int id)
        {
            var ok = await _repo.EliminarClienteAsync(id);
            return ok ? CustomResponse<ClienteDto>.Ok() :
                        CustomResponse<ClienteDto>.Error("No se pudo eliminar el cliente");
        }
    }
}
