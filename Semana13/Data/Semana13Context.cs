using Microsoft.EntityFrameworkCore;
using Semana13.Models;

namespace Semana13.Data
{
    public class Semana13Context : DbContext
    {
        public Semana13Context(DbContextOptions<Semana13Context> options) : base(options)
        {
        }

        public DbSet<Grade> Grades { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tabla Grade
            modelBuilder.Entity<Grade>(entity =>
            {
                entity.HasKey(e => e.GradeId);
                entity.Property(e => e.GradeName).HasMaxLength(45);
                entity.Property(e => e.Description).HasMaxLength(45);
            });

            // Tabla Course
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.Name).HasMaxLength(45);
            });

            // Tabla Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.FirstName).HasMaxLength(45);
                entity.Property(e => e.LastName).HasMaxLength(45);
                entity.Property(e => e.Phone).HasMaxLength(45);
                entity.Property(e => e.Email).HasMaxLength(45);

                entity.HasOne(d => d.Grade)
                    .WithMany(p => p.Students)
                    .HasForeignKey(d => d.GradeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Tabla Enrollment
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);

                entity.HasOne(d => d.Student)
                    .WithMany(p => p.Enrollments)
                    .HasForeignKey(d => d.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Course)
                    .WithMany(p => p.Enrollments)
                    .HasForeignKey(d => d.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}