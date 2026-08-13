using DrivingSchoolSystem_Instructor.Models;
using DrivingSchoolSystem_Instructor.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace DrivingSchoolSystem_Instructor.Controllers
{
    public class InstructorController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Helper to get logged-in Instructor (hardcoded for demonstration)
        private int GetCurrentInstructorId()
        {
            return 1; // Replace with actual Session or User.Identity logic
        }

        // Automatic Status Updater for Past Uncompleted Lessons
        private void AutoMarkAbsentLessons(int instructorId)
        {
            var overdueLessons = db.Lessons
                .Where(l => l.InstructorId == instructorId &&
                            l.ScheduledTime < DateTime.Now &&
                            l.Status == LessonStatus.Confirmed)
                .ToList();

            foreach (var lesson in overdueLessons)
            {
                lesson.Status = LessonStatus.Absent;
            }

            if (overdueLessons.Any())
            {
                db.SaveChanges();
            }
        }

        // GET: Dashboard
        public ActionResult Index()
        {
            int instructorId = GetCurrentInstructorId();
            AutoMarkAbsentLessons(instructorId);

            DateTime today = DateTime.Today;

            var model = new InstructorDashboardViewModel
            {
                LessonsToday = db.Lessons.Count(l => l.InstructorId == instructorId &&
                                                      DbFunctions.TruncateTime(l.ScheduledTime) == today &&
                                                      l.Status == LessonStatus.Confirmed),
                UpcomingLessons = db.Lessons.Count(l => l.InstructorId == instructorId &&
                                                        l.ScheduledTime >= DateTime.Now &&
                                                        l.Status == LessonStatus.Confirmed),
                CompletedLessons = db.Lessons.Count(l => l.InstructorId == instructorId &&
                                                         l.Status == LessonStatus.Completed),
                TotalStudents = db.Lessons.Where(l => l.InstructorId == instructorId)
                                          .Select(l => l.StudentId)
                                          .Distinct()
                                          .Count()
            };

            return View(model);
        }

        // GET: Schedule & Students
        public ActionResult Schedule(string tab = "Upcoming")
        {
            int instructorId = GetCurrentInstructorId();
            AutoMarkAbsentLessons(instructorId);

            var model = new ScheduleStudentsViewModel
            {
                ActiveTab = tab,
                UpcomingLessons = db.Lessons.Include(l => l.Student)
                    .Where(l => l.InstructorId == instructorId && l.Status == LessonStatus.Confirmed && l.ScheduledTime >= DateTime.Now)
                    .OrderBy(l => l.ScheduledTime)
                    .ToList(),

                HistoryLessons = db.Lessons.Include(l => l.Student)
                    .Where(l => l.InstructorId == instructorId && (l.Status == LessonStatus.Completed || l.Status == LessonStatus.Absent || l.ScheduledTime < DateTime.Now))
                    .OrderByDescending(l => l.ScheduledTime)
                    .ToList(),

                AssignedStudents = db.Students
                    .Where(s => s.Lessons.Any(l => l.InstructorId == instructorId))
                    .Select(s => new StudentRosterViewModel
                    {
                        FullName = s.FullName,
                        Email = s.Email,
                        Phone = s.PhoneNumber,
                        CompletedLessonsCount = s.Lessons.Count(l => l.InstructorId == instructorId && l.Status == LessonStatus.Completed),
                        TotalLessonsCount = s.Lessons.Count(l => l.InstructorId == instructorId)
                    }).ToList()
            };

            return View(model);
        }

        // POST: Mark Complete
        [HttpPost]
        public ActionResult MarkComplete(int lessonId)
        {
            var lesson = db.Lessons.Find(lessonId);
            if (lesson != null)
            {
                lesson.Status = LessonStatus.Completed;
                db.SaveChanges();
            }
            return RedirectToAction("Schedule", new { tab = "Upcoming" });
        }

        // POST: Mark Absent
        [HttpPost]
        public ActionResult MarkAbsent(int lessonId)
        {
            var lesson = db.Lessons.Find(lessonId);
            if (lesson != null)
            {
                lesson.Status = LessonStatus.Absent;
                db.SaveChanges();
            }
            return RedirectToAction("Schedule", new { tab = "Upcoming" });
        }

        // GET: Profile
        public ActionResult Profile()
        {
            int instructorId = GetCurrentInstructorId();
            var instructor = db.Instructors.Find(instructorId);
            return View(instructor);
        }

        // POST: Profile Update
        [HttpPost]
        public ActionResult Profile(Instructor model)
        {
            if (ModelState.IsValid)
            {
                var instructor = db.Instructors.Find(model.InstructorId);
                if (instructor != null)
                {
                    instructor.FullName = model.FullName;
                    instructor.Phone = model.Phone;
                    instructor.DateOfBirth = model.DateOfBirth;
                    instructor.Address = model.Address;
                    db.SaveChanges();
                }
                return RedirectToAction("Profile");
            }
            return View(model);
        }

        // GET: Notifications
        public ActionResult Notifications()
        {
            int instructorId = GetCurrentInstructorId();
            var notifications = db.Notifications
                .Where(n => n.InstructorId == instructorId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
            return View(notifications);
        }
    }
}