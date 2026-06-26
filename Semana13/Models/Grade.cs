namespace Semana13.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public string? GradeName { get; set; }
        public string? Description { get; set; }
        public bool IsEnabled { get; set; } = true;

        public virtual ICollection<Student>? Students { get; set; }
    }
}
