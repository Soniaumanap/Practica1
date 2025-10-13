using PracticaProgramada01DAL.Entidades;

namespace PracticaProgramada01DAL.Repositorios
{
    public class ClientesRepositorio : IClientesRepositorio
    {
        // Datos en memoria
        private readonly List<Cliente> _clientes = new()
        {
            new Cliente {
                Id = 1,
                Nombre = "Juan",
                Apellido = "Pérez",
                Telefonos = new List<Telefono> {
                    new Telefono { Id = 1, Numero = "8888-8888" },
                    new Telefono { Id = 2, Numero = "2222-2222" },
                },
                Correos = new List<Correo> {
                    new Correo { Id = 1, Email = "juan.perez@gmail.com" }
                }
            },
            new Cliente {
                Id = 2,
                Nombre = "María",
                Apellido = "Gómez",
                Telefonos = new List<Telefono> {
                    new Telefono { Id = 3, Numero = "8777-7777" }
                },
                Correos = new List<Correo> {
                    new Correo { Id = 3, Email = "maria.gomez@hotmail.com" }
                }
            }
        };


        public async Task<List<Cliente>> ObtenerClientesAsync()
            => _clientes.ToList();

        public async Task<Cliente?> ObtenerClientePorIdAsync(int id)
            => _clientes.FirstOrDefault(c => c.Id == id);

        public async Task<bool> AgregarClienteAsync(Cliente cliente)
        {
            cliente.Id = _clientes.Any() ? _clientes.Max(c => c.Id) + 1 : 1;

            // Asignar Ids únicos a teléfonos
            int nextTelId = _clientes.SelectMany(c => c.Telefonos).Any()
                ? _clientes.SelectMany(c => c.Telefonos).Max(t => t.Id) + 1 : 1;

            foreach (var t in cliente.Telefonos)
                t.Id = nextTelId++;

            _clientes.Add(cliente);
            return true;
        }

        public async Task<bool> ActualizarClienteAsync(Cliente cliente)
        {
            var existente = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
            if (existente is null) return false;

            existente.Nombre = cliente.Nombre;
            existente.Apellido = cliente.Apellido;

            // Reemplazo simple de la lista (agrega/quita/actualiza)
            // Asegura Ids para nuevos teléfonos
            int nextTelId = _clientes.SelectMany(c => c.Telefonos).Any()
                ? _clientes.SelectMany(c => c.Telefonos).Max(t => t.Id) + 1 : 1;
            foreach (var t in cliente.Telefonos.Where(t => t.Id == 0))
                t.Id = nextTelId++;
            existente.Telefonos = cliente.Telefonos.ToList();

            int nextCorreoId = _clientes.SelectMany(c => c.Correos).Any()
                ? _clientes.SelectMany(c => c.Correos).Max(t => t.Id) + 1 : 1;
            foreach (var t in cliente.Correos.Where(t => t.Id == 0))
                t.Id = nextCorreoId++;
            existente.Correos = cliente.Correos.ToList();

            return true;
        }

        public async Task<bool> EliminarClienteAsync(int id)
        {
            var c = _clientes.FirstOrDefault(x => x.Id == id);
            if (c is null) return false;
            _clientes.Remove(c);
            return true;
        }
    }
}
