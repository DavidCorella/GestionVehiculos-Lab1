using GestionVehiculos.BL;
using GestionVehiculos.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionVehiculos.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioDeVehiculosController : ControllerBase
    {
        private readonly IAdministradorVehiculos _admin;

        public ServicioDeVehiculosController(IAdministradorVehiculos admin)
        {
            _admin = admin;
        }


        [HttpGet("ObtengaVehiculo")]
        public async Task<ActionResult<Vehiculo>> ObtengaVehiculo(int id)
        {
            var persona = await _admin.ObtengaVehiculoAsync(id);
            if (persona == null)
                return NotFound();
            return Ok(persona);
        }

        [HttpPost("Agregue")]
        public async Task<IActionResult> Agregue([FromBody] Vehiculo vehiculo)
        {
            await _admin.AgregueAsync(vehiculo);
            return Ok();
        }

        [HttpPut("EditeVehiculo")]
        public async Task<IActionResult> EditeVehiculo([FromBody] Vehiculo persona)
        {
            await _admin.EditeVehiculoAsync(persona);
            return Ok();
        }

        [HttpDelete("Elimine")]
        public async Task<ActionResult<bool>> ElimineVehiculo(int id)
        {
            var vehiculo = await _admin.EliminarVehiculoAsync(id);
            if (!vehiculo)
                return NotFound();
            return Ok(vehiculo);
        }

    }
}
