using CrudMantenimientos.Models;
using CrudMantenimientos.Repositories;

namespace CrudMantenimientos.Services
{
    public class MantenimientoService
    {
        private readonly MantenimientoRepository _mantenimientoRepository;
        private readonly CatalogoRepository _catalogoRepository;

        private static readonly HashSet<string> EstadosPermitidos = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pendiente",
            "En proceso",
            "Completado",
            "Cancelado"
        };

        public MantenimientoService(
            MantenimientoRepository mantenimientoRepository,
            CatalogoRepository catalogoRepository)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _catalogoRepository = catalogoRepository;
        }

        public List<Mantenimiento> Listar()
        {
            return _mantenimientoRepository.ObtenerTodos();
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            if (id <= 0) return null;
            return _mantenimientoRepository.ObtenerPorId(id);
        }

        public (bool Exito, string Mensaje) Crear(Mantenimiento modelo)
        {
            var errorValidacion = ValidarMantenimiento(modelo);
            if (errorValidacion != null)
            {
                return (false, errorValidacion);
            }

            modelo.Estado = NormalizarEstado(modelo.Estado);
            modelo.Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones)
                ? null
                : modelo.Observaciones.Trim();

            try
            {
                _mantenimientoRepository.Crear(modelo);
                return (true, "Mantenimiento registrado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al registrar el mantenimiento: {ex.Message}");
            }
        }

        public (bool Exito, string Mensaje) Actualizar(Mantenimiento modelo)
        {
            if (modelo.Id <= 0)
            {
                return (false, "El identificador del mantenimiento no es válido.");
            }

            var existente = _mantenimientoRepository.ObtenerPorId(modelo.Id);
            if (existente == null)
            {
                return (false, "El mantenimiento que intenta editar no existe.");
            }

            var errorValidacion = ValidarMantenimiento(modelo);
            if (errorValidacion != null)
            {
                return (false, errorValidacion);
            }

            modelo.Estado = NormalizarEstado(modelo.Estado);
            modelo.Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones)
                ? null
                : modelo.Observaciones.Trim();

            try
            {
                var actualizado = _mantenimientoRepository.Actualizar(modelo);
                return actualizado
                    ? (true, "Mantenimiento actualizado correctamente.")
                    : (false, "No se pudo actualizar el registro.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al actualizar el mantenimiento: {ex.Message}");
            }
        }

        public (bool Exito, string Mensaje) CambiarEstado(int id, string estado)
        {
            if (id <= 0)
            {
                return (false, "Identificador de mantenimiento no válido.");
            }

            if (string.IsNullOrWhiteSpace(estado) || !EstadosPermitidos.Contains(estado.Trim()))
            {
                return (false, "El estado seleccionado no es válido.");
            }

            var existente = _mantenimientoRepository.ObtenerPorId(id);
            if (existente == null)
            {
                return (false, "No se encontró el mantenimiento indicado.");
            }

            try
            {
                var ok = _mantenimientoRepository.CambiarEstado(id, NormalizarEstado(estado));
                return ok
                    ? (true, "Estado del mantenimiento actualizado.")
                    : (false, "No se pudo cambiar el estado.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al cambiar el estado: {ex.Message}");
            }
        }

        public (bool Exito, string Mensaje) Eliminar(int id)
        {
            if (id <= 0)
            {
                return (false, "Identificador no válido para eliminar.");
            }

            try
            {
                var eliminado = _mantenimientoRepository.Eliminar(id);
                return eliminado
                    ? (true, "Mantenimiento eliminado correctamente.")
                    : (false, "El mantenimiento no existía o ya fue eliminado.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al eliminar el mantenimiento: {ex.Message}");
            }
        }

        private string? ValidarMantenimiento(Mantenimiento modelo)
        {
            if (modelo.IdVehiculo <= 0 || !_catalogoRepository.ExisteVehiculo(modelo.IdVehiculo))
            {
                return "Debe seleccionar un vehículo válido registrado en la base de datos.";
            }

            if (modelo.IdTipoMantenimiento <= 0 || !_catalogoRepository.ExisteTipoMantenimiento(modelo.IdTipoMantenimiento))
            {
                return "Debe seleccionar un tipo de mantenimiento válido.";
            }

            if (modelo.Fecha == default || modelo.Fecha.Year < 1990 || modelo.Fecha.Year > 2100)
            {
                return "Ingrese una fecha válida.";
            }

            if (modelo.Kilometraje < 0)
            {
                return "El kilometraje no puede ser negativo.";
            }

            if (string.IsNullOrWhiteSpace(modelo.Estado) || !EstadosPermitidos.Contains(modelo.Estado.Trim()))
            {
                return "Debe seleccionar un estado válido (Pendiente, En proceso, Completado o Cancelado).";
            }

            if (!string.IsNullOrEmpty(modelo.Observaciones) && modelo.Observaciones.Length > 500)
            {
                return "Las observaciones no pueden exceder los 500 caracteres.";
            }

            return null;
        }

        private static string NormalizarEstado(string estado)
        {
            return estado.Trim() switch
            {
                var s when s.Equals("Pendiente", StringComparison.OrdinalIgnoreCase) => "Pendiente",
                var s when s.Equals("En proceso", StringComparison.OrdinalIgnoreCase) => "En proceso",
                var s when s.Equals("Completado", StringComparison.OrdinalIgnoreCase) => "Completado",
                var s when s.Equals("Cancelado", StringComparison.OrdinalIgnoreCase) => "Cancelado",
                _ => "Pendiente"
            };
        }
    }
}