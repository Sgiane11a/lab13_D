namespace Semana13.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public DateTime Date { get; set; }

        // 🔥 ESTO TE FALTA
        public bool IsEnabled { get; set; } = true;

        public virtual Student? Student { get; set; }
        public virtual Course? Course { get; set; }
    }
}