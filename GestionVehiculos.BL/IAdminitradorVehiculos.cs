using GestionVehiculos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVehiculos.BL
{
    public interface IAdministradorVehiculos
    {

        Task AgregueAsync(Vehiculo vehiculo);
        Task<Vehiculo?> ObtengaVehiculoAsync(int id);
        Task EditeVehiculoAsync(Vehiculo vehiculo);
        Task<bool> EliminarVehiculoAsync(int id);
    }
}
