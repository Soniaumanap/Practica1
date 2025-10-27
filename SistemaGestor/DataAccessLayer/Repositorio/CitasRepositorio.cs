using DataAccessLayer.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositorio
{
    public class CitasRepositorio : ICitasRepositorio
    {
        // Simulación de base de datos en memoria
        private List<Citas> citas = new List<Citas>()
        {
            new Citas { Id = 1, ClienteId = 1, VehiculoId = 1, FechaCita = new DateTime(2025, 10, 30, 9, 0, 0), Estado = "Ingresada" },
            new Citas { Id = 2, ClienteId = 2, VehiculoId = 2, FechaCita = new DateTime(2025, 10, 31, 14, 30, 0), Estado = "Concluida" },
            new Citas { Id = 3, ClienteId = 1, VehiculoId = 3, FechaCita = new DateTime(2025, 11, 1, 10, 0, 0), Estado = "Cancelada" }
        };

        public async Task<List<Citas>> ObtenerCitasAsync()
        {
            return citas;
        }

        public async Task<Citas> ObtenerCitaPorIdAsync(int id)
        {
            var cita = citas.FirstOrDefault(c => c.Id == id);
            return cita;
        }

        public async Task<bool> AgregarCitaAsync(Citas cita)
        {
            cita.Id = citas.Any() ? citas.Max(c => c.Id) + 1 : 1;
            cita.Estado = "Ingresada"; // toda cita nueva inicia así
            citas.Add(cita);
            return true;
        }

        public async Task<bool> ActualizarCitaAsync(Citas cita)
        {
            var citaExistente = citas.FirstOrDefault(c => c.Id == cita.Id);
            if (citaExistente == null)
                return false;

            citaExistente.ClienteId = cita.ClienteId;
            citaExistente.VehiculoId = cita.VehiculoId;
            citaExistente.FechaCita = cita.FechaCita;
            citaExistente.Estado = cita.Estado; // ← editable según el enunciado

            return true;
        }

        public async Task<bool> EliminarCitaAsync(int id)
        {
            var cita = citas.FirstOrDefault(c => c.Id == id);
            if (cita != null)
            {
                citas.Remove(cita);
                return true;
            }
            return false;
        }
    }
}
