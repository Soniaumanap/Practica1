using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada01BLL.Dtos
{
    public class CorreoDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;
    }
}
