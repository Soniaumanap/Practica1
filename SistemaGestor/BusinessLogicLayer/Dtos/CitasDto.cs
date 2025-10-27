using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Dtos
{
    public class CitasDto
    {
        public int Id { get; set; }                 // Identificador interno de la cita

        public int ClienteId { get; set; }          // Cliente que agenda la cita
        public int VehiculoId { get; set; }         // Vehículo que se va a lavar

        public DateTime FechaCita { get; set; }     // Fecha y hora de la cita

        public string Estado { get; set; } = "Ingresada";
        // Estados válidos según el enunciado:
        // - "Ingresada"
        // - "Cancelada"
        // - "Concluida"
    }
}
