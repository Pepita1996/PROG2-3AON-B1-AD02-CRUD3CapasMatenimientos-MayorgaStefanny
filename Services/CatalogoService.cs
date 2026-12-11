using CrudMantenimientos.Models;
using CrudMantenimientos.Repositories;

namespace CrudMantenimientos.Services
{
    public class CatalogoService
    {
        private readonly CatalogoRepository _catalogoRepository;

        public CatalogoService(CatalogoRepository catalogoRepository)
        {
            _catalogoRepository = catalogoRepository;
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            return _catalogoRepository.ObtenerVehiculos();
        }

        public List<TipoMantenimiento> ObtenerTiposMantenimiento()
        {
            return _catalogoRepository.ObtenerTiposMantenimiento();
        }
    }
}