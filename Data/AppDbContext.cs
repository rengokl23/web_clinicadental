using Microsoft.EntityFrameworkCore;
using ClinicaDental.Models;

namespace ClinicaDental.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Doctor> Doctores { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cubiculo> Cubiculos { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
    }
}
