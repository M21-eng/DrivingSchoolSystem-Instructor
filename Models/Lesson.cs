using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrivingSchoolSystem_Instructor.Models
{
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public string Title { get; set; } // e.g., "Beginner Lesson", "Parallel Parking"

        public DateTime ScheduledTime { get; set; }

        public string VehicleDetails { get; set; } // e.g., "Toyota Corolla Quest (TK 001 GP)"

        public string Notes { get; set; }

        public LessonStatus Status { get; set; } = LessonStatus.Confirmed;

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        [ForeignKey("Instructor")]
        public int InstructorId { get; set; }
        public virtual Instructor Instructor { get; set; }
    }
}