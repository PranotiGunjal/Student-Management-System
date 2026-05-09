using Microsoft.EntityFrameworkCore;
using Students.Models;

namespace Students.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Student { get; set; }
        public DbSet<Department> Department { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("department");
                entity.HasKey(d => d.DepartmentId);
                entity.Property(d => d.DepartmentId)
                      .HasColumnName("departmentid")
                      .ValueGeneratedOnAdd();  // ✅ Works with SQL Server IDENTITY column
                entity.Property(d => d.DepartmentName)
                      .HasColumnName("departmentname");
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("student");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Id)
                      .HasColumnName("id")
                      .ValueGeneratedOnAdd();  // ✅ Works with SQL Server IDENTITY column
                entity.Property(s => s.Name)
                      .HasColumnName("name");
                entity.Property(s => s.Email)
                      .HasColumnName("email");
                entity.Property(s => s.Country)
                      .HasColumnName("country");
                entity.Property(s => s.State)
                      .HasColumnName("state");
                entity.Property(s => s.DepartmentId)
                      .HasColumnName("departmentid");
            });
        }
    }
}