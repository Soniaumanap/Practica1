using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Entidades
{
    public class Clientes
    {
        public int Id { get; set; }
        public string NumeroCuenta { get; set; } = string.Empty;
        public string EstadoCuenta { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime FechaUnion { get; set; }
    }
}
