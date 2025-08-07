namespace EFCoreCodeFirstPractice1.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // Relationships
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
