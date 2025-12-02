using GestionEmpleados_Razor.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEmpleados_Razor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
