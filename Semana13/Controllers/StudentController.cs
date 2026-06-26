using Microsoft.AspNetCore.Mvc;
using Semana13.Data;
using Semana13.Dtos.Request;
using Semana13.Dtos.Response;
using Semana13.Models;

namespace Semana13.Controllers
{
    [Route("api/students")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly Semana13Context _context;

        public StudentController(Semana13Context context)
        {
            _context = context;
        }

        // =========================================================
        // CRUD BASE DE STUDENT
        // =========================================================

        [HttpGet]
        public List<StudentResponseV1> GetAll()
        {
            return _context.Students
                .Where(s => s.IsEnabled)
                .Select(s => new StudentResponseV1
                {
                    StudentId = s.StudentId,
                    GradeId = s.GradeId,
                    GradeName = s.Grade != null ? s.Grade.GradeName : null,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email
                })
                .OrderByDescending(s => s.LastName)
                .ToList();
        }

        [HttpGet("{id}")]
        public StudentResponseV1? GetById(int id)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == id && s.IsEnabled);

            if (student == null) return null;

            return new StudentResponseV1
            {
                StudentId = student.StudentId,
                GradeId = student.GradeId,
                GradeName = student.Grade != null ? student.Grade.GradeName : null,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Phone = student.Phone,
                Email = student.Email
            };
        }

        [HttpPost]
        public string Register(StudentRequestV1 request)
        {
            try
            {
                if (request.GradeId <= 0)
                    throw new Exception("Grade is required.");

                if (string.IsNullOrWhiteSpace(request.FirstName))
                    throw new Exception("First name is required.");

                if (string.IsNullOrWhiteSpace(request.LastName))
                    throw new Exception("Last name is required.");

                var grade = _context.Grades
                    .FirstOrDefault(g => g.GradeId == request.GradeId && g.IsEnabled);

                if (grade == null)
                    throw new Exception("Grade not found.");

                var student = new Student
                {
                    GradeId = request.GradeId,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Phone = request.Phone,
                    Email = request.Email,
                    IsEnabled = true
                };

                _context.Students.Add(student);
                _context.SaveChanges();

                return "Student registered successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpPut("{id}")]
        public string Update(int id, StudentRequestV1 request)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.StudentId == id && s.IsEnabled);

                if (student == null)
                    throw new Exception("Student not found.");

                if (request.GradeId <= 0)
                    throw new Exception("Grade is required.");

                if (string.IsNullOrWhiteSpace(request.FirstName))
                    throw new Exception("First name is required.");

                if (string.IsNullOrWhiteSpace(request.LastName))
                    throw new Exception("Last name is required.");

                var grade = _context.Grades
                    .FirstOrDefault(g => g.GradeId == request.GradeId && g.IsEnabled);

                if (grade == null)
                    throw new Exception("Grade not found.");

                student.GradeId = request.GradeId;
                student.FirstName = request.FirstName;
                student.LastName = request.LastName;
                student.Phone = request.Phone;
                student.Email = request.Email;

                _context.SaveChanges();

                return "Student updated successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpDelete("{id}")]
        public string Delete(int id)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.StudentId == id && s.IsEnabled);

                if (student == null)
                    throw new Exception("Student not found.");

                student.IsEnabled = false;

                _context.SaveChanges();

                return "Student deleted successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // =========================================================
        // FILTROS / CONSULTAS DEL ENUNCIADO
        // =========================================================

        // 1) Buscar estudiantes por nombre, apellido y email
        // ordenado descendente por apellido
        [HttpGet("search")]
        public List<StudentResponseV1> SearchStudents(string? name, string? lastname, string? email)
        {
            var query = _context.Students
                .Where(s => s.IsEnabled);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.FirstName != null && s.FirstName.Contains(name));

            if (!string.IsNullOrWhiteSpace(lastname))
                query = query.Where(s => s.LastName != null && s.LastName.Contains(lastname));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(s => s.Email != null && s.Email.Contains(email));

            return query
                .Select(s => new StudentResponseV1
                {
                    StudentId = s.StudentId,
                    GradeId = s.GradeId,
                    GradeName = s.Grade != null ? s.Grade.GradeName : null,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email
                })
                .OrderByDescending(s => s.LastName)
                .ToList();
        }

        // 2) Buscar estudiantes por nombre y grado
        // devuelve datos del estudiante y del grado
        [HttpGet("search-by-name-grade")]
        public List<StudentGradeResponseV1> SearchByNameAndGrade(string? name, string? grade)
        {
            var query = _context.Students
                .Where(s => s.IsEnabled && s.Grade != null && s.Grade.IsEnabled);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.FirstName != null && s.FirstName.Contains(name));

            if (!string.IsNullOrWhiteSpace(grade))
                query = query.Where(s => s.Grade != null &&
                                         s.Grade.GradeName != null &&
                                         s.Grade.GradeName.Contains(grade));

            return query
                .Select(s => new StudentGradeResponseV1
                {
                    StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Phone = s.Phone,
                    Email = s.Email,
                    GradeId = s.GradeId,
                    GradeName = s.Grade != null ? s.Grade.GradeName : null,
                    GradeDescription = s.Grade != null ? s.Grade.Description : null
                })
                .OrderByDescending(s => s.FirstName)
                .ToList();
        }

        // 3) Lista de estudiantes matriculados por nombre del curso
        // retorna datos de estudiante, curso y matrícula
        // ordenado por curso y luego por apellido
        [HttpGet("enrollments-by-course")]
        public List<EnrollmentResponseV1> GetEnrollmentsByCourse(string? courseName)
        {
            var query = _context.Enrollments
                .Where(e =>
                    e.IsEnabled &&
                    e.Student != null && e.Student.IsEnabled &&
                    e.Course != null && e.Course.IsEnabled);

            if (!string.IsNullOrWhiteSpace(courseName))
                query = query.Where(e => e.Course != null &&
                                         e.Course.Name != null &&
                                         e.Course.Name.Contains(courseName));

            return query
                .Select(e => new EnrollmentResponseV1
                {
                    EnrollmentId = e.EnrollmentId,
                    Date = e.Date,

                    StudentId = e.StudentId,
                    StudentFirstName = e.Student != null ? e.Student.FirstName : null,
                    StudentLastName = e.Student != null ? e.Student.LastName : null,
                    StudentPhone = e.Student != null ? e.Student.Phone : null,
                    StudentEmail = e.Student != null ? e.Student.Email : null,

                    GradeId = e.Student != null ? e.Student.GradeId : 0,
                    GradeName = e.Student != null && e.Student.Grade != null ? e.Student.Grade.GradeName : null,

                    CourseId = e.CourseId,
                    CourseName = e.Course != null ? e.Course.Name : null,
                    Credit = e.Course != null ? e.Course.Credit : 0
                })
                .OrderBy(e => e.CourseName)
                .ThenBy(e => e.StudentLastName)
                .ToList();
        }

        // 4) Lista de estudiantes matriculados por grado
        // retorna datos de estudiante, curso y matrícula
        // ordenado por curso y luego por apellido
        [HttpGet("enrollments-by-grade")]
        public List<EnrollmentResponseV1> GetEnrollmentsByGrade(string? grade)
        {
            var query = _context.Enrollments
                .Where(e =>
                    e.IsEnabled &&
                    e.Student != null && e.Student.IsEnabled &&
                    e.Student.Grade != null && e.Student.Grade.IsEnabled &&
                    e.Course != null && e.Course.IsEnabled);

            if (!string.IsNullOrWhiteSpace(grade))
                query = query.Where(e => e.Student != null &&
                                         e.Student.Grade != null &&
                                         e.Student.Grade.GradeName != null &&
                                         e.Student.Grade.GradeName.Contains(grade));

            return query
                .Select(e => new EnrollmentResponseV1
                {
                    EnrollmentId = e.EnrollmentId,
                    Date = e.Date,

                    StudentId = e.StudentId,
                    StudentFirstName = e.Student != null ? e.Student.FirstName : null,
                    StudentLastName = e.Student != null ? e.Student.LastName : null,
                    StudentPhone = e.Student != null ? e.Student.Phone : null,
                    StudentEmail = e.Student != null ? e.Student.Email : null,

                    GradeId = e.Student != null ? e.Student.GradeId : 0,
                    GradeName = e.Student != null && e.Student.Grade != null ? e.Student.Grade.GradeName : null,

                    CourseId = e.CourseId,
                    CourseName = e.Course != null ? e.Course.Name : null,
                    Credit = e.Course != null ? e.Course.Credit : 0
                })
                .OrderBy(e => e.CourseName)
                .ThenBy(e => e.StudentLastName)
                .ToList();
        }
    }
}