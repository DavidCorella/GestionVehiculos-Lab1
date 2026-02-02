using GestionVehiculos.BL;
using GestionVehiculos.Model;
using Microsoft.EntityFrameworkCore;


namespace GestionVehiculos.DA
{
    public class VehiculoRepository : IVehiculosRepository
    {
        private readonly DBContexto _context;

        public VehiculoRepository(DBContexto context)
        {
            _context = context;
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            return await _context.Vehiculo.FirstOrDefaultAsync(p => p.Id == id);
        }


        public async Task AgregarAsync(Vehiculo vehiculo)
        {
            await _context.Vehiculo.AddAsync(vehiculo);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Vehiculo vehiculo)
        {
            _context.Vehiculo.Update(vehiculo);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarPorIdAsync(int id)
        {
            var vehiculo = await ObtenerPorIdAsync(id);
            if (vehiculo != null)
            {
                _context.Vehiculo.Remove(vehiculo);
                await _context.SaveChangesAsync();
            }
        }
    }
}
