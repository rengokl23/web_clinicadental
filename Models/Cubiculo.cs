using System.ComponentModel.DataAnnotations;

namespace ClinicaDental.Models
{
    public class Cubiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(2, ErrorMessage = "El código debe tener 2 caracteres")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre o descripción es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
    }
}
