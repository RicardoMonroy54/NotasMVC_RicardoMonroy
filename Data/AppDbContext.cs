using Microsoft.EntityFrameworkCore;
using NotasMVC.Models;

namespace NotasMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tabla Estudiantes
        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    }
}
