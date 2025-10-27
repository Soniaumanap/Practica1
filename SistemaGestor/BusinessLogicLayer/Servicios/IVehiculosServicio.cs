using BusinessLogicLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Servicios
{
    public interface IVehiculosServicio
    {
        Task<CustomResponse<VehiculosDto>> ObtenerVehiculoPorIdAsync(int id);
        Task<CustomResponse<List<VehiculosDto>>> ObtenerVehiculosAsync();
        Task<CustomResponse<VehiculosDto>> AgregarVehiculoAsync(VehiculosDto VehiculoDto);
        Task<CustomResponse<VehiculosDto>> ActualizarVehiculoAsync(VehiculosDto VehiculoDto);
        Task<CustomResponse<VehiculosDto>> EliminarVehiculoAsync(int id);
    }
}
