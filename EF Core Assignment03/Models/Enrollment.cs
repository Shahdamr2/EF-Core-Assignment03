using EF_Core_Assignment03.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Models
{
    internal class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; }

        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }

    }
}
