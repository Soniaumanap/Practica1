using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada01BLL.Dtos
{
    public class ClienteDto
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [MinLength(0)]
        public List<TelefonoDto> Telefonos { get; set; } = new();

        [MinLength(0)]
        public List<CorreoDto> Correos { get; set; } = new();
    }
}
