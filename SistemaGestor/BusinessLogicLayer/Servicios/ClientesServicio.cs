using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entidades;
using DataAccessLayer.Repositorio;

namespace BusinessLogicLayer.Servicios
{
    public class ClientesServicio : IClientesServicio
    {
        private readonly IClientesRepositorio _clientesRepositorio;
        private readonly IMapper _mapper;

        public ClientesServicio(IClientesRepositorio clientesRepositorio, IMapper mapper)
        {
            _clientesRepositorio = clientesRepositorio;
            _mapper = mapper;
        }

        public async Task<CustomResponse<ClientesDto>> ActualizarClienteAsync(ClientesDto clienteDto)
        {
            var respuesta = new CustomResponse<ClientesDto>();

            var entidad = _mapper.Map<Clientes>(clienteDto);

            // Validación de negocio
            var validaciones = ValidarClienteEntidad(entidad);
            if (validaciones.EsError)
            {
                return validaciones;
            }

            var updateOk = await _clientesRepositorio.ActualizarClienteAsync(entidad);
            if (!updateOk)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo actualizar el cliente (no existe, identificación duplicada o menor de edad).";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<ClientesDto>> AgregarClienteAsync(ClientesDto clienteDto)
        {
            var respuesta = new CustomResponse<ClientesDto>();

            // Convertir DTO a entidad de datos
            var entidad = _mapper.Map<Clientes>(clienteDto);

            // Validación de negocio ANTES de intentar guardar
            var validaciones = ValidarClienteEntidad(entidad);
            if (validaciones.EsError)
            {
                return validaciones;
            }

            // Intentar guardar
            var insertOk = await _clientesRepositorio.AgregarClienteAsync(entidad);
            if (!insertOk)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo agregar el cliente (identificación duplicada o menor de edad).";
                return respuesta;
            }

            // Si se agregó bien, devolvemos el cliente agregado (mapeado de vuelta a DTO)
            respuesta.Data = _mapper.Map<ClientesDto>(entidad);
            return respuesta;
        }

        public async Task<CustomResponse<ClientesDto>> EliminarClienteAsync(int id)
        {
            var respuesta = new CustomResponse<ClientesDto>();

            var deleteOk = await _clientesRepositorio.EliminarClienteAsync(id);

            if (!deleteOk)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo eliminar el cliente";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<ClientesDto>> ObtenerClientePorIdAsync(int id)
        {
            var respuesta = new CustomResponse<ClientesDto>();

            var cliente = await _clientesRepositorio.ObtenerClientePorIdAsync(id);

            var validaciones = ValidarClienteEntidad(cliente);
            if (validaciones.EsError)
            {
                return validaciones;
            }

            respuesta.Data = _mapper.Map<ClientesDto>(cliente);
            return respuesta;
        }

        public async Task<CustomResponse<List<ClientesDto>>> ObtenerClientesAsync()
        {
            var respuesta = new CustomResponse<List<ClientesDto>>();

            var listaClientes = await _clientesRepositorio.ObtenerClientesAsync();

            // Mapeo entidad -> DTO
            var listaClientesDto = _mapper.Map<List<ClientesDto>>(listaClientes);

            respuesta.Data = listaClientesDto;
            return respuesta;
        }
        /// <summary>
        /// Reglas de negocio que vienen del enunciado:
        /// - No menores de edad.
        /// - Cliente debe existir.
        /// (La identificación duplicada ya la está manejando el Servicio en Agregar/Actualizar.)
        /// </summary>
        private CustomResponse<ClientesDto> ValidarClienteEntidad(Clientes cliente)
        {
            var respuesta = new CustomResponse<ClientesDto>();

            if (cliente == null)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "Cliente no encontrado";
                return respuesta;
            }

            // Calcular edad con la fecha de nacimiento que definiste en tu entidad Clientes
            var edadCalculada = System.DateTime.Now.Year - cliente.FechaNacimiento.Year
                - (System.DateTime.Now.DayOfYear < cliente.FechaNacimiento.DayOfYear ? 1 : 0);

            if (edadCalculada < 18)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pueden registrar clientes menores de edad";
                return respuesta;
            }

            // Podés agregar más validaciones aquí si querés
            // ejemplo: que Identificacion no venga vacía, que Telefono no esté vacío, etc.

            return respuesta;
        }
    }
}
