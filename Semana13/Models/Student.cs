namespace Semana13.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        public int GradeId { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsEnabled { get; set; } = true;

        public virtual Grade? Grade { get; set; }
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
    }
}
