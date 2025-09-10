using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDental.Data;

namespace ClinicaDental.Controllers
{
    public class PacienteController : Controller
    {
        private readonly AppDbContext _context;

        public PacienteController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Panel()
        {
            var pacienteCodigo = HttpContext.Session.GetString("PacienteCodigo");
            if (string.IsNullOrEmpty(pacienteCodigo))
                return RedirectToAction("Index", "PacienteLogin");

            var consultas = await _context.Consultas
                .Where(c => c.PacienteCodigo == pacienteCodigo)
                .OrderBy(c => c.Fecha)
                .ThenBy(c => c.Hora)
                .Select(c => new
                {
                    c.Fecha,
                    c.Hora,
                    c.Motivo,
                    DoctorNombre = _context.Doctores
                        .Where(d => d.Codigo == c.DoctorCodigo)
                        .Select(d => d.Nombre)
                        .FirstOrDefault(),
                    CubiculoNombre = _context.Cubiculos
                        .Where(cb => cb.Codigo == c.CubiculoCodigo)
                        .Select(cb => cb.Nombre)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return View(consultas);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home"); // Vista con los dos logins
        }
    }
}
