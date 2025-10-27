using BusinessLogicLayer.Dtos;
using BusinessLogicLayer.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ProyectoClientes.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ILogger<ClientesController> _logger;
        private readonly IClientesServicio _clientesServicio;

        public ClientesController(ILogger<ClientesController> logger, IClientesServicio clientesServicio)
        {
            _logger = logger;
            _clientesServicio = clientesServicio;
        }

        // Página principal (vista con tabla, modal, etc.)
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Listado de Clientes";
            return View();
        }

        // GET: usado por DataTable/AJAX para cargar la lista
        public async Task<IActionResult> ObtenerClientes()
        {
            var respuesta = await _clientesServicio.ObtenerClientesAsync();
            return Json(respuesta);
        }

        // GET: obtener un cliente específico (por ejemplo para cargar datos en modal de edición)
        public async Task<IActionResult> ObtenerClientePorId(int id)
        {
            var respuesta = await _clientesServicio.ObtenerClientePorIdAsync(id);
            return Json(respuesta);
        }

        // POST: crear cliente nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCliente(ClientesDto clienteDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<ClientesDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            var respuesta = await _clientesServicio.AgregarClienteAsync(clienteDto);
            return Json(respuesta);
        }

        // POST: editar cliente existente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCliente(ClientesDto clienteDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<ClientesDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            var respuesta = await _clientesServicio.ActualizarClienteAsync(clienteDto);
            return Json(respuesta);
        }

        // POST: eliminar cliente
        [HttpPost]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            var respuesta = await _clientesServicio.EliminarClienteAsync(id);
            return Json(respuesta);
        }
    }
}
