using GestionVehiculos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionVehiculos.BL
{
    public interface IVehiculosRepository
    {
        Task AgregarAsync(Vehiculo vehiculo);
        Task ActualizarAsync(Vehiculo vehiculo);
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task EliminarPorIdAsync(int id);
    }
}
