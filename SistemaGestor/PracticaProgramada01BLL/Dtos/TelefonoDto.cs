using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada01BLL.Dtos
{
    public class TelefonoDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número es obligatorio")]
        [StringLength(20)]
        public string Numero { get; set; } = string.Empty;
    }
}
