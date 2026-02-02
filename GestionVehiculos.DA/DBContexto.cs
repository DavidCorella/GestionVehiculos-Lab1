using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionVehiculos.DA
{
    public class DBContexto:DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options) : base(options)
        {
        }

        public DbSet<Model.Vehiculo> Vehiculo { get; set; }



    }
}
