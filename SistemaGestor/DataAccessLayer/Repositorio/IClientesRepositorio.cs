using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Entidades;

namespace DataAccessLayer.Repositorio
{
    public interface IClientesRepositorio
    {
        Task<Clientes> ObtenerClientePorIdAsync(int id);
        Task<List<Clientes>> ObtenerClientesAsync();
        Task<bool> AgregarClienteAsync(Clientes cliente);
        Task<bool> ActualizarClienteAsync(Clientes cliente);
        Task<bool> EliminarClienteAsync(int id);
    }
}
