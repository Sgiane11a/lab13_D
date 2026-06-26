namespace Semana13.Dtos.Response
{
    public class StudentGradeResponseV1
    {
        public int StudentId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public int GradeId { get; set; }
        public string? GradeName { get; set; }
        public string? GradeDescription { get; set; }
    }
}
