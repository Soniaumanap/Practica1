using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entidades
{
    public class Clientes
    {
        public int Id { get; set; }                  // Identificador interno
        public string Identificacion { get; set; } = string.Empty; // Cédula o identificación única
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }             // Necesaria para validar mayoría de edad
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

        // Propiedad calculada (no se guarda en BD)
        public int Edad => DateTime.Now.Year - FechaNacimiento.Year -
                           (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);
    }
}
