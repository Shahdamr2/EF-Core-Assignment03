using EF_Core_Assignment03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assignment03.Data
{
    public class OnlineLearningDbContext : DbContext

    {

        public OnlineLearningDbContext()
        {
        }
        public OnlineLearningDbContext(DbContextOptions<OnlineLearningDbContext> options)
        : base(options)
        {
        }

        public DbSet<Instructors> Instructors { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(OnlineLearningDbContext).Assembly
            );

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS04;Database=OnlineLearningDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
