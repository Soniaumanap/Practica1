using BusinessLogicLayer.Dtos;
using BusinessLogicLayer.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ProyectoClientes.Controllers
{
    public class CitasController : Controller
    {
        private readonly ILogger<CitasController> _logger;
        private readonly ICitasServicio _citasServicio;

        public CitasController(ILogger<CitasController> logger, ICitasServicio citasServicio)
        {
            _logger = logger;
            _citasServicio = citasServicio;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Listado de Citas";
            return View();
        }

        public async Task<IActionResult> ObtenerCitas()
        {
            var respuesta = await _citasServicio.ObtenerCitasAsync();
            return Json(respuesta);
        }

        public async Task<IActionResult> ObtenerCitaPorId(int id)
        {
            var respuesta = await _citasServicio.ObtenerCitaPorIdAsync(id);
            return Json(respuesta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCita(CitasDto citaDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<CitasDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            var respuesta = await _citasServicio.AgregarCitaAsync(citaDto);
            return Json(respuesta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCita(CitasDto citaDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<CitasDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            // Aquí es donde se puede actualizar FechaCita y también Estado ("Ingresada", "Cancelada", "Concluida")
            var respuesta = await _citasServicio.ActualizarCitaAsync(citaDto);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarCita(int id)
        {
            var respuesta = await _citasServicio.EliminarCitaAsync(id);
            return Json(respuesta);
        }
    }
}
