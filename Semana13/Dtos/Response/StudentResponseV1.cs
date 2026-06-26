namespace Semana13.Dtos.Response
{
    public class StudentResponseV1
    {
        public int StudentId { get; set; }
        public int GradeId { get; set; }
        public string? GradeName { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
