using System.ComponentModel.DataAnnotations;

namespace ClinicaDental.Models
{
    public class Consulta
    {
        public int Id { get; set; }

        [Required]
        public string PacienteCodigo { get; set; } = string.Empty;

        [Required]
        public string DoctorCodigo { get; set; } = string.Empty;

        [Required]
        public string CubiculoCodigo { get; set; } = string.Empty;

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan Hora { get; set; }

        public string Motivo { get; set; } = string.Empty;
    }
}
