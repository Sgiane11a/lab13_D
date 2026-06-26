using Microsoft.AspNetCore.Mvc;
using Semana13.Data;
using Semana13.Dtos.Request;
using Semana13.Dtos.Response;
using Semana13.Models;

namespace Semana13.Controllers
{
    [Route("api/grades")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly Semana13Context _context;

        public GradeController(Semana13Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<GradeResponseV1> GetAll()
        {
            return _context.Grades
                .Where(g => g.IsEnabled)
                .Select(g => new GradeResponseV1
                {
                    GradeId = g.GradeId,
                    GradeName = g.GradeName,
                    Description = g.Description
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public GradeResponseV1? GetById(int id)
        {
            var grade = _context.Grades
                .FirstOrDefault(g => g.GradeId == id && g.IsEnabled);

            if (grade == null) return null;

            return new GradeResponseV1
            {
                GradeId = grade.GradeId,
                GradeName = grade.GradeName,
                Description = grade.Description
            };
        }

        [HttpPost]
        public string Register(GradeRequestV1 request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.GradeName))
                    throw new Exception("Grade name is required.");

                var grade = new Grade
                {
                    GradeName = request.GradeName,
                    Description = request.Description,
                    IsEnabled = true
                };

                _context.Grades.Add(grade);
                _context.SaveChanges();

                return "Grade registered successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [HttpPut("{id}")]
        public string Update(int id, GradeRequestV1 request)
        {
            try
            {
                var grade = _context.Grades
                    .FirstOrDefault(g => g.GradeId == id && g.IsEnabled);

                if (grade == null)
                    throw new Exception("Grade not found.");

                if (string.IsNullOrWhiteSpace(request.GradeName))
                    throw new Exception("Grade name is required.");

                grade.GradeName = request.GradeName;
                grade.Description = request.Description;

                _context.SaveChanges();

                return "Grade updated successfully.";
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
                var grade = _context.Grades
                    .FirstOrDefault(g => g.GradeId == id && g.IsEnabled);

                if (grade == null)
                    throw new Exception("Grade not found.");

                grade.IsEnabled = false;

                _context.SaveChanges();

                return "Grade deleted successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}