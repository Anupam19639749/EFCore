using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreCodeFirstPractice1Console.Models
{
    public class User
    {
        public int UserId { get; set; } // Primary Key
        public string Name { get; set; }
        public string Email { get; set; }

        // Navigation property
        public List<TaskItem> Tasks { get; set; }
    }
}
