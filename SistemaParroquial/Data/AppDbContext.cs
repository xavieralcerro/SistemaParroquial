using Microsoft.EntityFrameworkCore;
using SistemaParroquial.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SistemaParroquial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<Bautismo> Bautismos { get; set; }
        public DbSet<Confirmacion> Confirmaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar nombres de tablas
            modelBuilder.Entity<Persona>().ToTable("personas");
            modelBuilder.Entity<Bautismo>().ToTable("bautismos");
            modelBuilder.Entity<Confirmacion>().ToTable("confirmaciones");

            // Índice único para DNI
            modelBuilder.Entity<Persona>()
                .HasIndex(p => p.DNI)
                .IsUnique();
        }
    }
}