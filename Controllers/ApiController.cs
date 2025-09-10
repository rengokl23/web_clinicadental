using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;

namespace ClinicaDental.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("agenda")]
        public IActionResult GetAgenda(string? cubiculoCodigo, string? doctorCodigo)
        {
            if (!string.IsNullOrEmpty(cubiculoCodigo))
            {
                var ocupaciones = _context.Consultas
                    .Where(c => c.CubiculoCodigo == cubiculoCodigo)
                    .OrderBy(c => c.Fecha)
                    .ThenBy(c => c.Hora)
                    .Select(c => new
                    {
                        Fecha = c.Fecha.ToString("yyyy-MM-dd"),
                        Hora = c.Hora.ToString(@"hh\:mm"),
                        c.Motivo,
                        DoctorNombre = _context.Doctores
                            .Where(d => d.Codigo == c.DoctorCodigo)
                            .Select(d => d.Nombre)
                            .FirstOrDefault(),
                        PacienteNombre = _context.Pacientes
                            .Where(p => p.Codigo == c.PacienteCodigo)
                            .Select(p => p.Nombre)
                            .FirstOrDefault()
                    })
                    .ToList();

                return Ok(ocupaciones);
            }

            if (!string.IsNullOrEmpty(doctorCodigo))
            {
                var agenda = _context.Consultas
                    .Where(c => c.DoctorCodigo == doctorCodigo)
                    .OrderBy(c => c.Fecha)
                    .ThenBy(c => c.Hora)
                    .Select(c => new
                    {
                        Fecha = c.Fecha.ToString("yyyy-MM-dd"),
                        Hora = c.Hora.ToString(@"hh\:mm"),
                        c.Motivo,
                        CubiculoNombre = _context.Cubiculos
                            .Where(cb => cb.Codigo == c.CubiculoCodigo)
                            .Select(cb => cb.Nombre)
                            .FirstOrDefault(),
                        PacienteNombre = _context.Pacientes
                            .Where(p => p.Codigo == c.PacienteCodigo)
                            .Select(p => p.Nombre)
                            .FirstOrDefault()
                    })
                    .ToList();

                return Ok(agenda);
            }

            return BadRequest("Debe seleccionar un consultorio o un doctor.");
        }
    }
}
