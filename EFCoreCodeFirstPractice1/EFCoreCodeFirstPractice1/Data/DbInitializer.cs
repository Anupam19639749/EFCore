using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EFCoreCodeFirstPractice1.Models;
namespace EFCoreCodeFirstPractice1.Data
{
    public class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // If data exists, return
            if (context.Courses.Any())
                return;

            // -------- Instructors --------
            var instructors = new Instructor[]
            {
                new Instructor { Name = "Dr. John Smith", Email = "john@example.com", Expertise = "Data Science" },
                new Instructor { Name = "Ms. Alice Ray", Email = "alice@example.com", Expertise = "Web Development" }
            };
            context.Instructors.AddRange(instructors);
            context.SaveChanges();

            // -------- Courses --------
            var courses = new Course[]
            {
                new Course { Title = "Intro to Python", Description = "Learn Python basics", Duration = 15, InstructorId = instructors[0].Id },
                new Course { Title = "React for Beginners", Description = "Frontend web dev with React", Duration = 10, InstructorId = instructors[1].Id }
            };
            context.Courses.AddRange(courses);
            context.SaveChanges();

            // -------- Students --------
            var students = new Student[]
            {
                new Student { Name = "Anupam Agrawal", Email = "anupam@example.com", EnrollmentDate = DateTime.Parse("2024-01-10") },
                new Student { Name = "Priya Singh", Email = "priya@example.com", EnrollmentDate = DateTime.Parse("2024-02-15") }
            };
            context.Students.AddRange(students);
            context.SaveChanges();

            // -------- Enrollments (Relation Table) --------
            var enrollments = new Enrollment[]
            {
                new Enrollment { CourseId = courses[0].Id, StudentId = students[0].Id, EnrollDate = DateTime.Now },
                new Enrollment { CourseId = courses[1].Id, StudentId = students[0].Id, EnrollDate = DateTime.Now },
                new Enrollment { CourseId = courses[1].Id, StudentId = students[1].Id, EnrollDate = DateTime.Now }
            };
            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();
        }

    }
}
