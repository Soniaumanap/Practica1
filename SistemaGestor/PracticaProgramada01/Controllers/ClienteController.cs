using Microsoft.AspNetCore.Mvc;
using PracticaProgramada01BLL.Dtos;
using PracticaProgramada01BLL.Servicios;
using PracticaProgramada01DAL.Entidades;

namespace PracticaProgramada01.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IClientesServicio _servicio;
        private readonly ILogger<ClienteController> _logger;

        public ClienteController(IClientesServicio servicio, ILogger<ClienteController> logger)
        {
            _servicio = servicio;
            _logger = logger;
        }

        // GET: Cliente
        public async Task<IActionResult> Index()
        {
            var r = await _servicio.ObtenerClientesAsync();
            return View(r.Data ?? new List<ClienteDto>());
        }

        // GET: Cliente/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var r = await _servicio.ObtenerClientePorIdAsync(id);
            if (r.EsError) return NotFound();
            return View(r.Data);
        }

        // GET: Cliente/Create
        public IActionResult Create() => View(new ClienteDto
        {
            Telefonos = new List<TelefonoDto> { new TelefonoDto() },
            Correos = new List<CorreoDto> { new CorreoDto() } 
        });

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteDto dto)
        {
            // Limpiar teléfonos vacíos
            dto.Telefonos = dto.Telefonos.Where(t => !string.IsNullOrWhiteSpace(t.Numero)).ToList();

            if (ModelState.IsValid)
            {
                var r = await _servicio.AgregarClienteAsync(dto);
                if (!r.EsError) return RedirectToAction(nameof(Index));
                ModelState.AddModelError(string.Empty, r.Mensaje);
            }
            return View(dto);
        }

        // GET: Cliente/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var r = await _servicio.ObtenerClientePorIdAsync(id);
            if (r.EsError) return NotFound();
            // Garantizar al menos una fila de teléfono en UI
            if (r.Data!.Telefonos.Count == 0) r.Data.Telefonos.Add(new TelefonoDto());
            if (r.Data!.Correos.Count == 0) r.Data.Correos.Add(new CorreoDto());
            return View(r.Data);
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteDto dto)
        {
            if (id != dto.Id) return NotFound();

            dto.Telefonos = dto.Telefonos.Where(t => !string.IsNullOrWhiteSpace(t.Numero)).ToList();

            if (ModelState.IsValid)
            {
                var r = await _servicio.ActualizarClienteAsync(dto);
                if (!r.EsError) return RedirectToAction(nameof(Index));
                ModelState.AddModelError(string.Empty, r.Mensaje);
            }
            return View(dto);
        }

        // GET: Cliente/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _servicio.ObtenerClientePorIdAsync(id);
            if (r.EsError) return NotFound();
            return View(r.Data);
        }

        // POST: Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _servicio.EliminarClienteAsync(id);
            if (!r.EsError) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, r.Mensaje);
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
