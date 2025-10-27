using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entidades;
using DataAccessLayer.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Servicios
{
    public class CitasServicio : ICitasServicio
    {
        private readonly ICitasRepositorio _citasRepositorio;
        private readonly IMapper _mapper;

        public CitasServicio(ICitasRepositorio citasRepositorio, IMapper mapper)
        {
            _citasRepositorio = citasRepositorio;
            _mapper = mapper;
        }
        public async Task<CustomResponse<CitasDto>> ActualizarCitaAsync(CitasDto citaDto)
        {
            var respuesta = new CustomResponse<CitasDto>();
            var entidad = _mapper.Map<Citas>(citaDto);

            var fueActualizada = await _citasRepositorio.ActualizarCitaAsync(entidad);
            if (!fueActualizada)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo actualizar la cita";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<CitasDto>> AgregarCitaAsync(CitasDto citaDto)
        {
            var respuesta = new CustomResponse<CitasDto>();
            var entidad = _mapper.Map<Citas>(citaDto);

            // Lógica simple: toda cita nueva inicia "Ingresada"
            entidad.Estado = "Ingresada";

            var fueAgregada = await _citasRepositorio.AgregarCitaAsync(entidad);
            if (!fueAgregada)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo agregar la cita";
                return respuesta;
            }

            respuesta.Data = _mapper.Map<CitasDto>(entidad);
            return respuesta;
        }

        public async Task<CustomResponse<CitasDto>> EliminarCitaAsync(int id)
        {
            var respuesta = new CustomResponse<CitasDto>();
            var fueEliminada = await _citasRepositorio.EliminarCitaAsync(id);

            if (!fueEliminada)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo eliminar la cita";
                return respuesta;
            }

            return respuesta;
        }

        public async Task<CustomResponse<CitasDto>> ObtenerCitaPorIdAsync(int id)
        {
            var respuesta = new CustomResponse<CitasDto>();
            var cita = await _citasRepositorio.ObtenerCitaPorIdAsync(id);

            if (cita == null)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "Cita no encontrada";
                return respuesta;
            }

            respuesta.Data = _mapper.Map<CitasDto>(cita);
            return respuesta;
        }

        public async Task<CustomResponse<List<CitasDto>>> ObtenerCitasAsync()
        {
            var respuesta = new CustomResponse<List<CitasDto>>();
            var citas = await _citasRepositorio.ObtenerCitasAsync();

            var citasDto = _mapper.Map<List<CitasDto>>(citas);
            respuesta.Data = citasDto;
            return respuesta;
        }
    }
}
