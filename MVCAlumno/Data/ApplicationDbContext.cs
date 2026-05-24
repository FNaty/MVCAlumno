using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCAlumno.Models;

namespace MVCAlumno.Data
{
    // Heredamos de IdentityDbContext para incluir las tablas de AspNetUsers, Roles, etc.
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Alumnos> Alumnos { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<AlumnoMateria> AlumnoMaterias { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // ¡Importante! Llama siempre a base.OnModelCreating primero para Identity.
            base.OnModelCreating(builder);

            // Configuración de la llave primaria compuesta
            builder.Entity<AlumnoMateria>()
                .HasKey(am => new { am.AlumnoId, am.MateriaId });

            // Relación: Alumno -> AlumnoMateria
            builder.Entity<AlumnoMateria>()
                .HasOne(am => am.Alumno)
                .WithMany(a => a.AlumnoMaterias)
                .HasForeignKey(am => am.AlumnoId);

            // Relación: Materia -> AlumnoMateria
            builder.Entity<AlumnoMateria>()
                .HasOne(am => am.Materia)
                .WithMany(m => m.AlumnoMaterias)
                .HasForeignKey(am => am.MateriaId);
        }
    }
}