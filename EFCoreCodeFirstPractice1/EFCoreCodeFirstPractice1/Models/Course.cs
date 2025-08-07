namespace EFCoreCodeFirstPractice1.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }

        // Foreign key
        public int InstructorId { get; set; }

        // Navigation property
        public Instructor Instructor { get; set; }

        // Many-to-many with students via Enrollment
        public ICollection<Enrollment> Enrollments { get; set; }
    }

}
