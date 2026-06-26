using Microsoft.AspNetCore.Mvc;
using Semana13.Data;
using Semana13.Dtos.Request;
using Semana13.Dtos.Response;
using Semana13.Models;

namespace Semana13.Controllers
{
    [Route("api/courses")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly Semana13Context _context;

        public CourseController(Semana13Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<CourseResponseV1> GetAll()
        {
            return _context.Courses
                .Where(c => c.IsEnabled)
                .Select(c => new CourseResponseV1
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Credit = c.Credit
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public CourseResponseV1? GetById(int id)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.CourseId == id && c.IsEnabled);

            if (course == null) return null;

            return new CourseResponseV1
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Credit = course.Credit
            };
        }

        [HttpPost]
        public string Register(CourseRequestV1 request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new Exception("Course name is required.");

                if (request.Credit <= 0)
                    throw new Exception("Credit must be greater than zero.");

                var course = new Course
                {
                    Name = request.Name,
                    Credit = request.Credit,
                    IsEnabled = true
                };

                _context.Courses.Add(course);
                _context.SaveChanges();

                return "Course registered successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpPut("{id}")]
        public string Update(int id, CourseRequestV1 request)
        {
            try
            {
                var course = _context.Courses
                    .FirstOrDefault(c => c.CourseId == id && c.IsEnabled);

                if (course == null)
                    throw new Exception("Course not found.");

                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new Exception("Course name is required.");

                if (request.Credit <= 0)
                    throw new Exception("Credit must be greater than zero.");

                course.Name = request.Name;
                course.Credit = request.Credit;

                _context.SaveChanges();

                return "Course updated successfully.";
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
                var course = _context.Courses
                    .FirstOrDefault(c => c.CourseId == id && c.IsEnabled);

                if (course == null)
                    throw new Exception("Course not found.");

                course.IsEnabled = false;

                _context.SaveChanges();

                return "Course deleted successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}