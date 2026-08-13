namespace DrivingSchoolSystem_Instructor.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using DrivingSchoolSystem_Instructor.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<DrivingSchoolSystem_Instructor.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DrivingSchoolSystem_Instructor.Models.ApplicationDbContext context)
        {
            // 1. Add Instructor (Id = 1)
            var instructor = new Instructor
            {
                InstructorId = 1,
                FullName = "John Driving Instructor",
                Email = "instructor@drivingschool.com",
                Phone = "0821234567"
            };
            context.Instructors.AddOrUpdate(i => i.InstructorId, instructor);

            // 2. Add Students
            var student1 = new Student
            {
                StudentId = 1,
                FullName = "Sipho Mkhize",
                Email = "sipho@gmail.com",
                PhoneNumber = "0719876543"
            };
            var student2 = new Student
            {
                StudentId = 2,
                FullName = "Sarah Jenkins",
                Email = "sarah@gmail.com",
                PhoneNumber = "0723334444"
            };
            context.Students.AddOrUpdate(s => s.StudentId, student1, student2);

            // 3. Add Lessons assigned to InstructorId = 1
            context.Lessons.AddOrUpdate(l => l.LessonId,
                new Lesson
                {
                    LessonId = 1,
                    Title = "Parallel Parking Practice",
                    ScheduledTime = DateTime.Today.AddHours(14), // Today at 2 PM
                    VehicleDetails = "Toyota Corolla Quest (TK 001 GP)",
                    Notes = "Focus on reverse parking alignment",
                    Status = LessonStatus.Confirmed,
                    InstructorId = 1,
                    StudentId = 1
                },
                new Lesson
                {
                    LessonId = 2,
                    Title = "Highway Driving",
                    ScheduledTime = DateTime.Now.AddDays(2), // 2 days from now
                    VehicleDetails = "Toyota Corolla Quest (TK 001 GP)",
                    Notes = "Lane changing and merging",
                    Status = LessonStatus.Confirmed,
                    InstructorId = 1,
                    StudentId = 2
                },
                new Lesson
                {
                    LessonId = 3,
                    Title = "Beginner Controls",
                    ScheduledTime = DateTime.Now.AddDays(-3), // 3 days ago
                    VehicleDetails = "Toyota Corolla Quest (TK 001 GP)",
                    Notes = "Clutch control and steering",
                    Status = LessonStatus.Completed,
                    InstructorId = 1,
                    StudentId = 1
                }
            );

            context.SaveChanges();
        }
    }
}
