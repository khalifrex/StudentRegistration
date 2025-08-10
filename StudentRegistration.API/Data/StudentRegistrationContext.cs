using Microsoft.EntityFrameworkCore;
using StudentRegistration.API.Models;

namespace StudentRegistration.API.Data
{
    public class StudentRegistrationContext : DbContext
    {
        public StudentRegistrationContext(DbContextOptions<StudentRegistrationContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Department entity
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.DepartmentName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(d => d.Description)
                    .HasMaxLength(500);
                entity.HasIndex(d => d.DepartmentName)
                    .IsUnique();
            });

            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.StudentId)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(s => s.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(s => s.LastName)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(s => s.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(s => s.PhoneNumber)
                    .HasMaxLength(20);
                entity.Property(s => s.Status)
                    .HasMaxLength(20)
                    .HasDefaultValue("Active");

                // Create indexes
                entity.HasIndex(s => s.StudentId).IsUnique();
                entity.HasIndex(s => s.Email).IsUnique();

                // Configure relationship
                entity.HasOne(s => s.Department)
                    .WithMany()
                    .HasForeignKey(s => s.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, DepartmentName = "Computer Science", Description = "Software development and computer systems", CreatedAt = DateTime.Now },
                new Department { Id = 2, DepartmentName = "Business Administration", Description = "Business management and administration", CreatedAt = DateTime.Now },
                new Department { Id = 3, DepartmentName = "Engineering", Description = "Various engineering disciplines", CreatedAt = DateTime.Now },
                new Department { Id = 4, DepartmentName = "Arts & Literature", Description = "Creative arts and literature studies", CreatedAt = DateTime.Now },
                new Department { Id = 5, DepartmentName = "Mathematics", Description = "Mathematical sciences and applications", CreatedAt = DateTime.Now }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, StudentId = "CS001", FirstName = "John", LastName = "Smith", Email = "john.smith@university.edu", PhoneNumber = "555-0101", DateOfBirth = new DateTime(2000, 5, 15), DepartmentId = 1, Status = "Active", CreatedAt = DateTime.Now },
                new Student { Id = 2, StudentId = "BA002", FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@university.edu", PhoneNumber = "555-0102", DateOfBirth = new DateTime(1999, 8, 22), DepartmentId = 2, Status = "Active", CreatedAt = DateTime.Now },
                new Student { Id = 3, StudentId = "EN003", FirstName = "Mike", LastName = "Brown", Email = "mike.brown@university.edu", PhoneNumber = "555-0103", DateOfBirth = new DateTime(2001, 2, 10), DepartmentId = 3, Status = "Active", CreatedAt = DateTime.Now },
                new Student { Id = 4, StudentId = "AL004", FirstName = "Emma", LastName = "Davis", Email = "emma.davis@university.edu", PhoneNumber = "555-0104", DateOfBirth = new DateTime(2000, 11, 5), DepartmentId = 4, Status = "Inactive", CreatedAt = DateTime.Now },
                new Student { Id = 5, StudentId = "MA005", FirstName = "David", LastName = "Wilson", Email = "david.wilson@university.edu", PhoneNumber = "555-0105", DateOfBirth = new DateTime(1998, 7, 18), DepartmentId = 5, Status = "Graduated", CreatedAt = DateTime.Now }
            );
        }
    }
}