namespace Semana13.Dtos.Response
{
    public class EnrollmentResponseV1
    {
        public int EnrollmentId { get; set; }
        public DateTime Date { get; set; }

        public int StudentId { get; set; }
        public string? StudentFirstName { get; set; }
        public string? StudentLastName { get; set; }
        public string? StudentPhone { get; set; }
        public string? StudentEmail { get; set; }

        public int GradeId { get; set; }
        public string? GradeName { get; set; }

        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public int Credit { get; set; }
    }
}