using PracticaProgramada01DAL.Entidades;

namespace PracticaProgramada01DAL.Repositorios
{
    public interface IClientesRepositorio
    {
        Task<List<Cliente>> ObtenerClientesAsync();
        Task<Cliente?> ObtenerClientePorIdAsync(int id);
        Task<bool> AgregarClienteAsync(Cliente cliente);
        Task<bool> ActualizarClienteAsync(Cliente cliente);
        Task<bool> EliminarClienteAsync(int id);
    }
}
