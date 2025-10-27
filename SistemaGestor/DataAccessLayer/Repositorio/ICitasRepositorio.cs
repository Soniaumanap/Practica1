using DataAccessLayer.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositorio
{
    public interface ICitasRepositorio
    {
        Task<Citas> ObtenerCitaPorIdAsync(int id);
        Task<List<Citas>> ObtenerCitasAsync();
        Task<bool> AgregarCitaAsync(Citas cita);
        Task<bool> ActualizarCitaAsync(Citas cita);
        Task<bool> EliminarCitaAsync(int id);
    }
}
