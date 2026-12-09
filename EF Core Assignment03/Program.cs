using EF_Core_Assignment03.Data;
using EF_Core_Assignment03.Models;
using EF_Core_Assignment03.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AddCategories();
            AddInstructor();
            AddCourse();
            AddStudents();

            PublishCourse();
            EnrollStudent();
            UpdateCoursePrice();
            UpdateStudentProgress();

            GetCourseById();
            GetCourseByIdUsingFirstOrDefault();
            GetCoursesByPriceRange();
            GetCategories();
            GetCourseRoster();

        }

        static void AddCategories()
        {
            using var context = new OnlineLearningDbContext();

            var parent = new Categories
            {
                Name = "Programming"
            };

            context.Categories.Add(parent);
            context.SaveChanges();

            var child = new Categories
            {
                Name = "C#",
                ParentCategoryId = parent.Id
            };

            context.Categories.Add(child);
            context.SaveChanges();

            Console.WriteLine("Categories added successfully!");
        }

        static void AddInstructor()
        {
            using var context = new OnlineLearningDbContext();

            var instructor = new Instructors
            {
                FullName = "Shahd Amr",
                Email = "shahd3amr7@gmail.com",
                Bio = "Backend Developer",
                JoinedDate = DateTime.Now
            };

            context.Instructors.Add(instructor);
            context.SaveChanges();

            Console.WriteLine("Instructor added successfully!");
            Console.WriteLine($"Generated ID: {instructor.Id}");
        }

        static void AddCourse()
        {
            using var context = new OnlineLearningDbContext();

            var course = new Courses
            {
                Title = "C# Fundamentals",
                Description = "Learn C# from scratch",
                Price = 500,
                IsPublished = false,
                PublishedDate = null,
                Level = CourseLevel.Beginner,
                InstructorId = 1,
                CategoryId = 1
            };

            context.Courses.Add(course);
            context.SaveChanges();

            Console.WriteLine("Course added successfully!");
            Console.WriteLine($"Generated ID: {course.Id}");
        }

        static void AddStudents()
        {
            using var context = new OnlineLearningDbContext();

            var students = new List<Students>
            {
                new Students
                {
                    FullName = "Ahmed Ali",
                    Email = "ahmed@example.com",
                    DateOfBirth = new DateTime(2002, 5, 10)
                },
                new Students
                {
                    FullName = "Mona Mohamed",
                    Email = "mona@example.com",
                    DateOfBirth = new DateTime(2001, 8, 15)
                },
                new Students
                {
                    FullName = "Omar Hassan",
                    Email = "omar@example.com",
                    DateOfBirth = new DateTime(2003, 3, 20)
                }
            };

            context.Students.AddRange(students);
            context.SaveChanges();

            Console.WriteLine("Students added successfully!");

            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Id} | Name: {student.FullName}");
            }
        }

        static void EnrollStudent()
        {
            using var context = new OnlineLearningDbContext();

            int studentId = 1;
            int courseId = 1;

            var student = context.Students.Find(studentId);

            if (student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine("Cannot enroll: Course is not published!");
                return;
            }

            var existingEnrollment = context.Enrollments.Find(studentId, courseId);

            if (existingEnrollment != null)
            {
                Console.WriteLine("Student is already enrolled in this course!");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            };

            context.Enrollments.Add(enrollment);
            context.SaveChanges();

            Console.WriteLine("Student enrolled successfully!");
        }

        static void GetCourseById()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            Console.WriteLine("Course Details (Find):");
            Console.WriteLine($"ID: {course.Id}");
            Console.WriteLine($"Title: {course.Title}");
            Console.WriteLine($"Price: {course.Price}");
            Console.WriteLine($"Level: {course.Level}");
            Console.WriteLine($"Published: {course.IsPublished}");
        }

        static void GetCourseByIdUsingFirstOrDefault()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;

            var course = context.Courses.FirstOrDefault(c => c.Id == courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            Console.WriteLine("Course Details (FirstOrDefault):");
            Console.WriteLine($"ID: {course.Id}");
            Console.WriteLine($"Title: {course.Title}");
            Console.WriteLine($"Price: {course.Price}");
        }

        static void GetCoursesByPriceRange()
        {
            using var context = new OnlineLearningDbContext();

            decimal minPrice = 100;
            decimal maxPrice = 1000;

            var courses = context.Courses
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .ToList();

            if (courses.Count == 0)
            {
                Console.WriteLine("No courses found in this price range.");
                return;
            }

            foreach (var course in courses)
            {
                Console.WriteLine($"Title: {course.Title} | Price: {course.Price}");
            }
        }

        static void GetCategories()
        {
            using var context = new OnlineLearningDbContext();

            var subCategories = context.Categories
                .Where(c => c.ParentCategoryId != null)
                .ToList();

            Console.WriteLine("Subcategories:");

            foreach (var category in subCategories)
            {
                Console.WriteLine($"{category.Name} | Parent ID: {category.ParentCategoryId}");
            }

            var topLevelCategories = context.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("\nTop-Level Categories:");

            foreach (var category in topLevelCategories)
            {
                Console.WriteLine(category.Name);
            }
        }

        static void GetCourseRoster()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;

            var studentIds = context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            if (studentIds.Count == 0)
            {
                Console.WriteLine("No students enrolled in this course.");
                return;
            }

            var students = context.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            Console.WriteLine("Course Roster:");

            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Id} | Name: {student.FullName}");
            }
        }

        static void UpdateCoursePrice()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;
            decimal newPrice = 750;

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            Console.WriteLine($"Old Price: {course.Price}");

            course.Price = newPrice;
            context.SaveChanges();

            Console.WriteLine("Course price updated successfully!");
            Console.WriteLine($"New Price: {course.Price}");
        }

        static void UpdateStudentProgress()
        {
            using var context = new OnlineLearningDbContext();

            int studentId = 1;
            int courseId = 1;
            decimal newProgress = 100;

            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100!");
                return;
            }

            var enrollment = context.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found!");
                return;
            }

            enrollment.ProgressPercentage = newProgress;

            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }

            context.SaveChanges();

            Console.WriteLine("Student progress updated successfully!");
            Console.WriteLine($"Progress: {enrollment.ProgressPercentage}%");
            Console.WriteLine($"Status: {enrollment.Status}");
        }

        static void PublishCourse()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            if (course.IsPublished)
            {
                Console.WriteLine("Course is already published!");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            context.SaveChanges();

            Console.WriteLine("Course published successfully!");
            Console.WriteLine($"Published Date: {course.PublishedDate}");
        }

        static void DeleteEnrollment()
        {
            using var context = new OnlineLearningDbContext();

            int studentId = 1;
            int courseId = 1;

            var enrollment = context.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found!");
                return;
            }

            context.Enrollments.Remove(enrollment);
            context.SaveChanges();

            Console.WriteLine("Enrollment deleted successfully!");
        }

        static void DeleteCategoryUnsafe()
        {
            using var context = new OnlineLearningDbContext();

            int categoryId = 1;

            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found!");
                return;
            }

            try
            {
                context.Categories.Remove(category);
                context.SaveChanges();

                Console.WriteLine("Category deleted successfully!");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Failed to delete category!");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Inner Message: {ex.InnerException?.Message}");
            }
        }

        static void DeleteCategorySafe()
        {
            using var context = new OnlineLearningDbContext();

            int categoryId = 1;

            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found!");
                return;
            }

            bool hasSubCategories = context.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            if (hasSubCategories)
            {
                Console.WriteLine("Cannot delete category because it has subcategories!");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();

            Console.WriteLine("Category deleted successfully!");
        }

        static void DeleteCourse()
        {
            using var context = new OnlineLearningDbContext();

            int courseId = 1;

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            int enrollmentsBefore = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine($"Enrollments before deletion: {enrollmentsBefore}");

            context.Courses.Remove(course);
            context.SaveChanges();

            int enrollmentsAfter = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine("Course deleted successfully!");
            Console.WriteLine($"Enrollments after deletion: {enrollmentsAfter}");
        }
    }
}