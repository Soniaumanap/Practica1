using BusinessLogicLayer.Dtos;
using BusinessLogicLayer.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ProyectoClientes.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly ILogger<VehiculosController> _logger;
        private readonly IVehiculosServicio _vehiculosServicio;

        public VehiculosController(ILogger<VehiculosController> logger, IVehiculosServicio vehiculosServicio)
        {
            _logger = logger;
            _vehiculosServicio = vehiculosServicio;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Listado de Vehículos";
            return View();
        }

        public async Task<IActionResult> ObtenerVehiculos()
        {
            var respuesta = await _vehiculosServicio.ObtenerVehiculosAsync();
            return Json(respuesta);
        }

        public async Task<IActionResult> ObtenerVehiculoPorId(int id)
        {
            var respuesta = await _vehiculosServicio.ObtenerVehiculoPorIdAsync(id);
            return Json(respuesta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearVehiculo(VehiculosDto vehiculoDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<VehiculosDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            var respuesta = await _vehiculosServicio.AgregarVehiculoAsync(vehiculoDto);
            return Json(respuesta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarVehiculo(VehiculosDto vehiculoDto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new CustomResponse<VehiculosDto>
                {
                    EsError = true,
                    Mensaje = "Error de validación"
                });
            }

            var respuesta = await _vehiculosServicio.ActualizarVehiculoAsync(vehiculoDto);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarVehiculo(int id)
        {
            var respuesta = await _vehiculosServicio.EliminarVehiculoAsync(id);
            return Json(respuesta);
        }
    }
}
