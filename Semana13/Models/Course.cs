namespace Semana13.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string? Name { get; set; }
        public int Credit { get; set; }
        public bool IsEnabled { get; set; } = true;

        public virtual ICollection<Enrollment>? Enrollments { get; set; }
    }
}
