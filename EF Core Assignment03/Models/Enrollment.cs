using EF_Core_Assignment03.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Models
{
    public class Enrollment
    {
        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; }

        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }

        public int StudentId { get; set; }
        public Students Student { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; }

    }
}
