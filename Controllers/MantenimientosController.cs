using CrudMantenimientos.Models;
using CrudMantenimientos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CrudMantenimientos.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly MantenimientoService _mantenimientoService;
        private readonly CatalogoService _catalogoService;

        public MantenimientosController(
            MantenimientoService mantenimientoService,
            CatalogoService catalogoService)
        {
            _mantenimientoService = mantenimientoService;
            _catalogoService = catalogoService;
        }

        public IActionResult Index()
        {
            var lista = _mantenimientoService.Listar();
            return View(lista);
        }

        public IActionResult Crear()
        {
            var modelo = new Mantenimiento
            {
                Fecha = DateTime.Today,
                Hora = new TimeSpan(9, 0, 0),
                Estado = "Pendiente"
            };

            CargarCatalogosEnViewBag(modelo.IdVehiculo, modelo.IdTipoMantenimiento, modelo.Estado);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Mantenimiento modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarCatalogosEnViewBag(modelo.IdVehiculo, modelo.IdTipoMantenimiento, modelo.Estado);
                ViewBag.ErrorMessage = "Revise los campos ingresados antes de guardar.";
                return View(modelo);
            }

            var resultado = _mantenimientoService.Crear(modelo);
            if (!resultado.Exito)
            {
                CargarCatalogosEnViewBag(modelo.IdVehiculo, modelo.IdTipoMantenimiento, modelo.Estado);
                ViewBag.ErrorMessage = resultado.Mensaje;
                return View(modelo);
            }

            TempData["SuccessMessage"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Editar(int id)
        {
            var mantenimiento = _mantenimientoService.ObtenerPorId(id);
            if (mantenimiento == null)
            {
                TempData["ErrorMessage"] = "No se encontró el mantenimiento solicitado.";
                return RedirectToAction(nameof(Index));
            }

            CargarCatalogosEnViewBag(
                mantenimiento.IdVehiculo,
                mantenimiento.IdTipoMantenimiento,
                mantenimiento.Estado);

            return View(mantenimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, Mantenimiento modelo)
        {
            if (id != modelo.Id)
            {
                TempData["ErrorMessage"] = "El identificador del registro no coincide.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                CargarCatalogosEnViewBag(modelo.IdVehiculo, modelo.IdTipoMantenimiento, modelo.Estado);
                ViewBag.ErrorMessage = "Revise los campos ingresados antes de actualizar.";
                return View(modelo);
            }

            var resultado = _mantenimientoService.Actualizar(modelo);
            if (!resultado.Exito)
            {
                CargarCatalogosEnViewBag(modelo.IdVehiculo, modelo.IdTipoMantenimiento, modelo.Estado);
                ViewBag.ErrorMessage = resultado.Mensaje;
                return View(modelo);
            }

            TempData["SuccessMessage"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            var resultado = _mantenimientoService.CambiarEstado(id, estado);
            if (resultado.Exito)
                TempData["SuccessMessage"] = resultado.Mensaje;
            else
                TempData["ErrorMessage"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            var resultado = _mantenimientoService.Eliminar(id);
            if (resultado.Exito)
                TempData["SuccessMessage"] = resultado.Mensaje;
            else
                TempData["ErrorMessage"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }

        private void CargarCatalogosEnViewBag(int? idVehiculoSeleccionado, int? idTipoSeleccionado, string? estadoSeleccionado)
        {
            var vehiculos = _catalogoService.ObtenerVehiculos();
            var tipos = _catalogoService.ObtenerTiposMantenimiento();

            ViewBag.Vehiculos = new SelectList(vehiculos, "Id", "Placa", idVehiculoSeleccionado);
            ViewBag.TiposMantenimiento = new SelectList(tipos, "Id", "Nombre", idTipoSeleccionado);

            var estados = new[] { "Pendiente", "En proceso", "Completado", "Cancelado" };
            ViewBag.Estados = estados;
            ViewBag.EstadoActual = string.IsNullOrWhiteSpace(estadoSeleccionado) ? "Pendiente" : estadoSeleccionado;
        }
    }
}