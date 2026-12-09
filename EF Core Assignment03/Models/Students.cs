using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Models
{
    public class Students
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }
}
