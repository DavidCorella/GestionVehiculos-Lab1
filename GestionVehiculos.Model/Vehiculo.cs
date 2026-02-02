using GestionVehiculos.DA;
using System.ComponentModel.DataAnnotations;

namespace GestionVehiculos.Model
{
    public class Vehiculo
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo Año es requerido")]
        public int anno { get; set; }

        [Required(ErrorMessage = "El campo modelo es requerido")]
        public String modelo { get; set; }

        [Required(ErrorMessage = "El campo traccion es requerido")]
        public Boolean traccion { get; set; }

        [Required(ErrorMessage = "El campo marca es requerido")]
        public Marca marca { get; set; }
    }
}

