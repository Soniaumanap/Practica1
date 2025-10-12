using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Entidades;

namespace DataAccessLayer.Repositorio
{
    public class ClientesRepositorio
    {
        private List<Clientes> clientes = new List<Clientes>()
{
    new Clientes
    {
        Id = 1,
        NumeroCuenta = "001-123456-01",
        EstadoCuenta = "Activa",
        Nombre = "Juan",
        Apellido = "Pérez",
        Balance = 2500.75m,
        FechaUnion = new DateTime(2021, 5, 12)
    },
    new Clientes
    {
        Id = 2,
        NumeroCuenta = "001-654321-02",
        EstadoCuenta = "Activa",
        Nombre = "María",
        Apellido = "Gómez",
        Balance = 4300.50m,
        FechaUnion = new DateTime(2020, 11, 3)
    },
    new Clientes
    {
        Id = 3,
        NumeroCuenta = "001-987654-03",
        EstadoCuenta = "Inactiva",
        Nombre = "Carlos",
        Apellido = "López",
        Balance = 1200.00m,
        FechaUnion = new DateTime(2022, 2, 25)
    }
};
        public async Task<bool> ActualizarClienteAsync(Clientes cliente)
        {
            var clienteExistente = clientes.FirstOrDefault(u => u.Id == cliente.Id);
            clienteExistente.NumeroCuenta = cliente.NumeroCuenta;
            clienteExistente.EstadoCuenta = cliente.EstadoCuenta;
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.Apellido = cliente.Apellido;
            clienteExistente.Balance = cliente.Balance;
            clienteExistente.FechaUnion = cliente.FechaUnion;

            return true;
        }

        public async Task<bool> AgregarClienteAsync(Clientes cliente)
        {
            cliente.Id = clientes.Any() ? clientes.Max(u => u.Id) + 1 : 1;
            clientes.Add(cliente);
            return true;
        }

        public async Task<bool> EliminarClienteAsync(int id)
        {
            var cliente = clientes.FirstOrDefault(u => u.Id == id);
            if (cliente != null)
            {
                clientes.Remove(cliente);
                return true;
            }
            return false;
        }

        public async Task<Clientes> ObtenerClientePorIdAsync(int id)
        {
            //SP //API // ETC
            var cliente = clientes.FirstOrDefault(u => u.Id == id);
            return cliente;
        }
        public async Task<List<Clientes>> ObtenerClientesAsync()
        {
            return clientes;
        }
    }
}
