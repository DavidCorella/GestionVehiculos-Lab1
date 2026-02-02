using GestionVehiculos.Model;

namespace GestionVehiculos.BL
{
    public class AdministradorVehiculos : IAdministradorVehiculos
    {
        private readonly IVehiculosRepository _vehiculosRepository;

        public AdministradorVehiculos(IVehiculosRepository vehiculosRepository)
        {
            _vehiculosRepository = vehiculosRepository;
        }

        public async Task AgregueAsync(Vehiculo vehiculo)
        {
            await _vehiculosRepository.AgregarAsync(vehiculo);
        }

        public async Task<Vehiculo?> ObtengaVehiculoAsync(int id)
        {
            return await _vehiculosRepository.ObtenerPorIdAsync(id);
        }

        public async Task EditeVehiculoAsync(Vehiculo vehiculo)
        {
            var VehiculoAModificar = await _vehiculosRepository.ObtenerPorIdAsync(vehiculo.Id);
            if (VehiculoAModificar != null)
            {
                VehiculoAModificar.anno = vehiculo.anno;
                VehiculoAModificar.modelo = vehiculo.modelo;
                VehiculoAModificar.marca = vehiculo.marca;
                VehiculoAModificar.traccion = vehiculo.traccion;
                await _vehiculosRepository.ActualizarAsync(VehiculoAModificar);
            }
        }
        public async Task<bool> EliminarVehiculoAsync(int id)
        {
            try {
                await _vehiculosRepository.EliminarPorIdAsync(id);
                return true;
            }
            catch { }

            return false;
        }
    }
}
