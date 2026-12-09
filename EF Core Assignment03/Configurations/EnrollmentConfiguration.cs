using EF_Core_Assignment03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => new { e.StudentId, e.CourseId });

            builder.Property(e => e.EnrollmentDate)
                .IsRequired();

            builder.Property(e => e.ProgressPercentage)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(e => e.FinalGrade)
                .HasPrecision(5, 2);

            builder.Property(e => e.Status)
                .IsRequired();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Enrollment_ProgressPercentage",
                    "[ProgressPercentage] >= 0 AND [ProgressPercentage] <= 100");

                t.HasCheckConstraint(
                    "CK_Enrollment_FinalGrade",
                    "[FinalGrade] IS NULL OR [Status] = 1");
            });

            // Student - Enrollment
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .IsRequired();

            // Course - Enrollment
            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .IsRequired();
        }
    }
}
