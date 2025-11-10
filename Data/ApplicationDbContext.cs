using Microsoft.EntityFrameworkCore;
using CodigoSeguro.Models;

namespace CodigoSeguro.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración adicional del modelo
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                
                entity.Property(e => e.UserID)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                // Removido el default GETUTCDATE() porque SQLite no lo soporta
                // La fecha se establecerá desde C# en el modelo
            });
        }
    }
}
