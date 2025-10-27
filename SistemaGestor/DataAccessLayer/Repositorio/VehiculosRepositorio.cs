using DataAccessLayer.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositorio
{
    public class VehiculosRepositorio : IVehiculosRepositorio
    {
        // Simulación de base de datos en memoria
        private List<Vehiculos> vehiculos = new List<Vehiculos>()
        {
            new Vehiculos
            {
                Id = 1,
                Placa = "ABC123",
                Marca = "BMW",
                Modelo = "M3 Competition",
                Anio = 2022,
                ClienteId = 1 // este carro pertenece al cliente 1
            },
            new Vehiculos
            {
                Id = 2,
                Placa = "XYZ890",
                Marca = "Mercedes-Benz",
                Modelo = "AMG GT",
                Anio = 2021,
                ClienteId = 2 // este carro pertenece al cliente 2
            },
            new Vehiculos
            {
                Id = 3,
                Placa = "LUX777",
                Marca = "Porsche",
                Modelo = "911 Turbo S",
                Anio = 2023,
                ClienteId = 1 // también del cliente 1
            }
        };

        // REGLA DE NEGOCIO IMPORTANTE:
        // "Un vehículo no puede tener 2 clientes"
        // => No podemos permitir que la misma placa esté asociada a dos clientes diferentes.

        public async Task<bool> AgregarVehiculoAsync(Vehiculos vehiculo)
        {
            // Validar que la placa no exista ya con otro cliente
            var conflicto = vehiculos.Any(v =>
                v.Placa.Trim().ToLower() == vehiculo.Placa.Trim().ToLower()
                && v.ClienteId != vehiculo.ClienteId);

            if (conflicto)
                return false;

            vehiculo.Id = vehiculos.Any() ? vehiculos.Max(v => v.Id) + 1 : 1;
            vehiculos.Add(vehiculo);
            return true;
        }

        public async Task<bool> ActualizarVehiculoAsync(Vehiculos vehiculo)
        {
            var existente = vehiculos.FirstOrDefault(v => v.Id == vehiculo.Id);
            if (existente == null)
                return false;

            // Validar conflicto de ownership al actualizar
            var conflicto = vehiculos.Any(v =>
                v.Id != vehiculo.Id &&
                v.Placa.Trim().ToLower() == vehiculo.Placa.Trim().ToLower() &&
                v.ClienteId != vehiculo.ClienteId);

            if (conflicto)
                return false;

            existente.Placa = vehiculo.Placa;
            existente.Marca = vehiculo.Marca;
            existente.Modelo = vehiculo.Modelo;
            existente.Anio = vehiculo.Anio;
            existente.ClienteId = vehiculo.ClienteId;

            return true;
        }

        public async Task<bool> EliminarVehiculoAsync(int id)
        {
            var vehiculo = vehiculos.FirstOrDefault(v => v.Id == id);
            if (vehiculo != null)
            {
                vehiculos.Remove(vehiculo);
                return true;
            }
            return false;
        }

        public async Task<Vehiculos> ObtenerVehiculoPorIdAsync(int id)
        {
            var vehiculo = vehiculos.FirstOrDefault(v => v.Id == id);
            return vehiculo;
        }

        public async Task<List<Vehiculos>> ObtenerVehiculosAsync()
        {
            return vehiculos;
        }
    }
}
