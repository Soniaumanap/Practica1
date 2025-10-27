using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Dtos
{
    public class VehiculosDto
    {
        public int Id { get; set; }                 // Identificador interno del vehículo
        public string Placa { get; set; } = string.Empty; // Identificador único del carro
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }

        // Relación con el dueño
        public int ClienteId { get; set; }          // A qué cliente pertenece este vehículo
    }
}
