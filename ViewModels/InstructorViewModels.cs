using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DrivingSchoolSystem_Instructor.Models;

namespace DrivingSchoolSystem_Instructor.ViewModels
{
    public class InstructorDashboardViewModel
    {
        public int LessonsToday { get; set; }
        public int UpcomingLessons { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalStudents { get; set; }
    }

    public class ScheduleStudentsViewModel
    {
        public string ActiveTab { get; set; } = "Upcoming"; // "Upcoming", "History", "Students"
        public List<Lesson> UpcomingLessons { get; set; }
        public List<Lesson> HistoryLessons { get; set; }
        public List<StudentRosterViewModel> AssignedStudents { get; set; }
    }

    public class StudentRosterViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int CompletedLessonsCount { get; set; }
        public int TotalLessonsCount { get; set; }
    }
}