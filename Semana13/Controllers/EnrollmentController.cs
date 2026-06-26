using Microsoft.AspNetCore.Mvc;
using Semana13.Data;
using Semana13.Dtos.Request;
using Semana13.Dtos.Response;
using Semana13.Models;

namespace Semana13.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly Semana13Context _context;

        public EnrollmentController(Semana13Context context)
        {
            _context = context;
        }

        // =========================
        // GET ALL ENROLLMENTS
        // =========================
        [HttpPost]
        public string Register(int studentId, int courseId)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.StudentId == studentId && s.IsEnabled);

                if (student == null)
                    throw new Exception("Student not found.");

                var course = _context.Courses
                    .FirstOrDefault(c => c.CourseId == courseId && c.IsEnabled);

                if (course == null)
                    throw new Exception("Course not found.");

                var enrollment = new Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    Date = DateTime.Now,
                    IsEnabled = true
                };

                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();

                return "Student enrolled successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}