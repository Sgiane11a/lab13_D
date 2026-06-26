namespace Semana13.Dtos.Request
{
    public class EnrollmentRequestV1
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
    }
}