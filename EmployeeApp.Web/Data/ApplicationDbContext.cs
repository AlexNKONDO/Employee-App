using EmployeeApp.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Web.Data;

public class ApplicationDbContext : DbContext
{
   public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
     : base(options)
   {
   }

   public DbSet<Employee> Employees { get; set; } = null!;

   /// <summary>
   /// Configuration du modèle (Fluent API)
   /// Alternative aux Data Annotations pour des configurations avancées
   /// </summary>
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Employee>(entity =>
      {
         // Empêche deux employés d'avoir le même username
         entity.HasIndex(e => e.Username)
             .IsUnique()
             .HasDatabaseName("IX_Employee_Username");

         // Empêche deux employés d'avoir le même email
         entity.HasIndex(e => e.Email)
             .IsUnique()
             .HasDatabaseName("IX_Employee_Email");

         // ====================================
         // CONFIGURATION DES COLONNES
         // ====================================
         entity.Property(e => e.Username)
             .IsRequired()
             .HasMaxLength(50);

         entity.Property(e => e.Email)
             .IsRequired()
             .HasMaxLength(100);

         entity.Property(e => e.Name)
             .IsRequired()
             .HasMaxLength(100);

         entity.Property(e => e.PasswordHash)
             .IsRequired();

         entity.Property(e => e.CreatedAt)
             .HasDefaultValueSql("GETUTCDATE()");
      });
   }
}