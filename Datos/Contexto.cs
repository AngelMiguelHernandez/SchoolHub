using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Datos
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }

        // Agregar los modelos de datos 
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Profesores> Profesores { get; set; }
        public DbSet<ProyectoWeb.Models.Grupo> Grupos { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<EstudianteGrupo> EstudiantesGrupos { get; set; }
        public DbSet<Horario> Horarios { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Horario>()
                .HasOne(h => h.Profesor)
                .WithMany()
                .HasForeignKey(h => h.Id_Profesor)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Horario>()
                .HasOne(h => h.Asignatura)
                .WithMany()
                .HasForeignKey(h => h.Id_Asignatura)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Horario>()
                .HasOne(h => h.Grupo)
                .WithMany()
                .HasForeignKey(h => h.Id_Grupo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Calificacion>()
         .HasIndex(c => new { c.ID_Estudiante, c.ID_Asignatura, c.Periodo })
         .IsUnique();

        }

        public DbSet<Calificacion> Calificaciones { get; set; }







    }
}
