using System;
using System.Collections.Generic;
using System.Text;
using EF_Core_Assignment03.Models.Enums;

namespace EF_Core_Assignment03.Models
{
    public class Courses
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }

        public DateTime? PublishedDate { get; set; }

        public CourseLevel Level { get; set; }


        public int InstructorId { get; set; }
        public Instructors Instructor { get; set; }

        public int CategoryId { get; set; }
        public Categories Category { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }
}
