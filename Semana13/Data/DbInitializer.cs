using Semana13.Data;
using Semana13.Models;

namespace Semana13.Data
{
    public static class DbInitializer
    {
        public static void Seed(Semana13Context context)
        {
            if (!context.Grades.Any())
            {
                context.Grades.AddRange(
                    new Grade { GradeName = "Primero", Description = "Primer grado", IsEnabled = true },
                    new Grade { GradeName = "Segundo", Description = "Segundo grado", IsEnabled = true },
                    new Grade { GradeName = "Tercero", Description = "Tercer grado", IsEnabled = true }
                );
                context.SaveChanges();
            }

            if (!context.Courses.Any())
            {
                context.Courses.AddRange(
                    new Course { Name = "Matemática", Credit = 4, IsEnabled = true },
                    new Course { Name = "Comunicación", Credit = 3, IsEnabled = true },
                    new Course { Name = "Historia", Credit = 2, IsEnabled = true }
                );
                context.SaveChanges();
            }

            if (!context.Students.Any())
            {
                var grade1 = context.Grades.First(g => g.GradeName == "Primero").GradeId;
                var grade2 = context.Grades.First(g => g.GradeName == "Segundo").GradeId;

                context.Students.AddRange(
                    new Student
                    {
                        GradeId = grade1,
                        FirstName = "Ana",
                        LastName = "Perez",
                        Phone = "999111222",
                        Email = "ana@correo.com",
                        IsEnabled = true
                    },
                    new Student
                    {
                        GradeId = grade2,
                        FirstName = "Luis",
                        LastName = "Torres",
                        Phone = "999333444",
                        Email = "luis@correo.com",
                        IsEnabled = true
                    },
                    new Student
                    {
                        GradeId = grade1,
                        FirstName = "Carla",
                        LastName = "Rojas",
                        Phone = "999555666",
                        Email = "carla@correo.com",
                        IsEnabled = true
                    }
                );
                context.SaveChanges();
            }

            if (!context.Enrollments.Any())
            {
                var student1 = context.Students.First(s => s.FirstName == "Ana").StudentId;
                var student2 = context.Students.First(s => s.FirstName == "Luis").StudentId;
                var student3 = context.Students.First(s => s.FirstName == "Carla").StudentId;

                var course1 = context.Courses.First(c => c.Name == "Matemática").CourseId;
                var course2 = context.Courses.First(c => c.Name == "Comunicación").CourseId;
                var course3 = context.Courses.First(c => c.Name == "Historia").CourseId;

                context.Enrollments.AddRange(
                    new Enrollment
                    {
                        StudentId = student1,
                        CourseId = course1,
                        Date = DateTime.Now,
                        IsEnabled = true
                    },
                    new Enrollment
                    {
                        StudentId = student1,
                        CourseId = course2,
                        Date = DateTime.Now.AddDays(-1),
                        IsEnabled = true
                    },
                    new Enrollment
                    {
                        StudentId = student2,
                        CourseId = course3,
                        Date = DateTime.Now.AddDays(-2),
                        IsEnabled = true
                    },
                    new Enrollment
                    {
                        StudentId = student3,
                        CourseId = course1,
                        Date = DateTime.Now.AddDays(-3),
                        IsEnabled = true
                    }
                );
                context.SaveChanges();
            }
        }
    }
}