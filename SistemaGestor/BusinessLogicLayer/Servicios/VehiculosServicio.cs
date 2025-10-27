using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entidades;
using DataAccessLayer.Repositorio;

namespace BusinessLogicLayer.Servicios
{
    public class VehiculosServicio : IVehiculosServicio
    {
        private readonly IVehiculosRepositorio _vehiculosRepositorio;
        private readonly IMapper _mapper;

        public VehiculosServicio(IVehiculosRepositorio vehiculosRepositorio, IMapper mapper)
        {
            _vehiculosRepositorio = vehiculosRepositorio;
            _mapper = mapper;
        }

        public async Task<CustomResponse<VehiculosDto>> ActualizarVehiculoAsync(VehiculosDto VehiculoDto)
        {
            var respuesta = new CustomResponse<VehiculosDto>();

            // Mapear DTO -> Entidad
            var entidad = _mapper.Map<Vehiculos>(VehiculoDto);

            // Llamar repositorio
            var fueActualizado = await _vehiculosRepositorio.ActualizarVehiculoAsync(entidad);

            // Si falló, marcar error
            if (!fueActualizado)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo actualizar el vehículo";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<VehiculosDto>> AgregarVehiculoAsync(VehiculosDto VehiculoDto)
        {
            var respuesta = new CustomResponse<VehiculosDto>();

            // Mapear DTO -> Entidad
            var entidad = _mapper.Map<Vehiculos>(VehiculoDto);

            // Insertar en repositorio
            var fueAgregado = await _vehiculosRepositorio.AgregarVehiculoAsync(entidad);

            if (!fueAgregado)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo agregar el vehículo";
                return respuesta;
            }

            // Si se agregó bien, devolvemos la info del vehículo agregado
            respuesta.Data = _mapper.Map<VehiculosDto>(entidad);
            return respuesta;
        }

        public async Task<CustomResponse<VehiculosDto>> EliminarVehiculoAsync(int id)
        {
            var respuesta = new CustomResponse<VehiculosDto>();

            var fueEliminado = await _vehiculosRepositorio.EliminarVehiculoAsync(id);

            if (!fueEliminado)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo eliminar el vehículo";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<VehiculosDto>> ObtenerVehiculoPorIdAsync(int id)
        {
            var respuesta = new CustomResponse<VehiculosDto>();

            var vehiculo = await _vehiculosRepositorio.ObtenerVehiculoPorIdAsync(id);

            // Validación básica: ¿existe?
            if (vehiculo == null)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "Vehículo no encontrado";
                return respuesta;
            }

            respuesta.Data = _mapper.Map<VehiculosDto>(vehiculo);
            return respuesta;
        }

        public async Task<CustomResponse<List<VehiculosDto>>> ObtenerVehiculosAsync()
        {
            var respuesta = new CustomResponse<List<VehiculosDto>>();

            var vehiculos = await _vehiculosRepositorio.ObtenerVehiculosAsync();

            var vehiculosDto = _mapper.Map<List<VehiculosDto>>(vehiculos);

            respuesta.Data = vehiculosDto;
            return respuesta;
        }
    }
}
