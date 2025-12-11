using Gestion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Gestion.Data
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options) { }

        public DbSet<Estudiante_Modelo> Estudiantes { get; set; }
        public DbSet<Libro_Modelo> Libros { get; set; }
        public DbSet<Prestamo_Modelo> Prestamos { get; set; }
        public DbSet<LibrosXPrestamo_Modelo> librosXPrestamos { get; set; }
        public DbSet<VisionCompleta> visionCompleta { get; set; }
        public DbSet<RespuestaUsuario> RespuestaUsuarios { get; set; }
    }
}
