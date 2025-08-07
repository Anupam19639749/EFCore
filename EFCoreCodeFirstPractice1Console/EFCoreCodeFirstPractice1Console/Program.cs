using EFCoreCodeFirstPractice1Console;
using EFCoreCodeFirstPractice1Console.Models;

var db = new AppDbContext();

// INser a new user
var user = new User
{
    Name = "Anupam Agrawal",
    Email = "Anupam@example.com"
};

db.Users.Add(user);
db.SaveChanges();

Console.WriteLine("User Added to the db successfully");
// Insert a new task for the user
var task = new TaskItem
{
    Title = "Complete EF Core project",
    Description = "Finish the Code First Console App with EF Core",
    Deadline = DateTime.Now.AddDays(3),
    IsCompleted = false,
    UserId = user.UserId // Associate with the user
};
db.Tasks.Add(task);
db.SaveChanges();

Console.WriteLine("Task for the user is Added to the db successfully");


// Retrieve and display all users and their tasks
var tasks = db.Tasks.ToList();
foreach (var t in tasks)
{
    Console.WriteLine($"Task: {t.Title}, Assigned to: {t.User.Name}, Deadline: {t.Deadline}, Completed: {t.IsCompleted}");
}