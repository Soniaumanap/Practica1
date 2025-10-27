using DataAccessLayer.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositorio
{
    public interface IVehiculosRepositorio
    {
        Task<Vehiculos> ObtenerVehiculoPorIdAsync(int id);
        Task<List<Vehiculos>> ObtenerVehiculosAsync();
        Task<bool> AgregarVehiculoAsync(Vehiculos vehiculo);
        Task<bool> ActualizarVehiculoAsync(Vehiculos vehiculo);
        Task<bool> EliminarVehiculoAsync(int id);
    }
}
