namespace EFCoreCodeFirstPractice1.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Expertise { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
