using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Entidades;

namespace DataAccessLayer.Repositorio
{
    public class ClientesRepositorio : IClientesRepositorio
    {
        private List<Clientes> clientes = new List<Clientes>()
        {
            new Clientes
    {
        Id = 1,
        Identificacion = "101230456",
        Nombre = "Juan",
        Apellido = "Pérez",
        FechaNacimiento = new DateTime(1994, 5, 21),
        Telefono = "8888-1234",
        Correo = "juan.perez@example.com",
        Direccion = "San José, Costa Rica"
    },
    new Clientes
    {
        Id = 2,
        Identificacion = "204560789",
        Nombre = "María",
        Apellido = "Gómez",
        FechaNacimiento = new DateTime(1998, 11, 3),
        Telefono = "8700-5678",
        Correo = "maria.gomez@example.com",
        Direccion = "Alajuela, Costa Rica"
    },
    new Clientes
    {
        Id = 3,
        Identificacion = "305780123",
        Nombre = "Carlos",
        Apellido = "López",
        FechaNacimiento = new DateTime(2000, 2, 25),
        Telefono = "8999-9012",
        Correo = "carlos.lopez@example.com",
        Direccion = "Heredia, Costa Rica"
    } };
        public async Task<bool> ActualizarClienteAsync(Clientes cliente)
        {
            var clienteExistente = clientes.FirstOrDefault(u => u.Id == cliente.Id);
            if (clienteExistente == null)
                return false;

            var edad = DateTime.Now.Year - cliente.FechaNacimiento.Year -
               (DateTime.Now.DayOfYear < cliente.FechaNacimiento.DayOfYear ? 1 : 0);
            if (edad < 18)
                return false;

            var otraPersonaConMismaIdentificacion = clientes.Any(u =>
                 u.Id != cliente.Id &&
                 u.Identificacion.Trim().ToLower() == cliente.Identificacion.Trim().ToLower());
            if (otraPersonaConMismaIdentificacion)
                return false;

            clienteExistente.Identificacion = cliente.Identificacion;
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.Apellido = cliente.Apellido;
            clienteExistente.FechaNacimiento = cliente.FechaNacimiento;
            clienteExistente.Telefono = cliente.Telefono;
            clienteExistente.Correo = cliente.Correo;
            clienteExistente.Direccion = cliente.Direccion;

            return true;
        }

        public async Task<bool> AgregarClienteAsync(Clientes cliente)
        {
            var identificacionDuplicada = clientes.Any(u =>
                u.Identificacion.Trim().ToLower() == cliente.Identificacion.Trim().ToLower());
            if (identificacionDuplicada)
                return false;

            var edad = DateTime.Now.Year - cliente.FechaNacimiento.Year -
                       (DateTime.Now.DayOfYear < cliente.FechaNacimiento.DayOfYear ? 1 : 0);
            if ( edad < 18)
                return false;
            cliente.Id = clientes.Any() ? clientes.Max(u => u.Id) + 1 : 1;
            clientes.Add(cliente);
            return false;
        }

        public async Task<bool> EliminarClienteAsync(int id)
        {
            var cliente = clientes.FirstOrDefault(u => u.Id == id);
            if (cliente == null)
            {
                clientes.Remove(cliente);
                return true;
            }
            return false;
        }

        public async Task<Clientes> ObtenerClientePorIdAsync(int id)
        {
            var cliente = clientes.FirstOrDefault(u => u.Id == id);
            return cliente;
        }

        public async Task<List<Clientes>> ObtenerClientesAsync()
        {
            return clientes;
        }
    }
}
