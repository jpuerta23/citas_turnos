using Microsoft.EntityFrameworkCore;
using SaludCitas.Models;

namespace SaludCitas.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Afiliado> Afiliados { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Turno> Turnos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // No mapear Persona porque es abstracta
            modelBuilder.Entity<Persona>().UseTptMappingStrategy();
            base.OnModelCreating(modelBuilder);
        }
    }

    
}