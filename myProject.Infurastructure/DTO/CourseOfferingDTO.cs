using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Domain.Model;

namespace myProject.Infurastructure.DTO
{
    public class CourseOfferingDTO
    {
       public List<NewCourseOfferingDTO>? CourseOfferings { get; set; }
        public NewCourseOfferingDTO NewCourseOffering { get; set; }
    }
    public class NewCourseOfferingDTO
    {
        public Guid Id { get; set; }
        [Required]
        public Guid Course_Id { get; set; }
        [Required]
        public Guid Instructor_Id { get; set; }
        [Required]
        public Guid Class_Room_Id { get; set; }
        public string? CourseName { get; set; }
        public string? InstructorName { get; set; }
        public string? Class_RoomName { get; set; }

        [Required(ErrorMessage = "Semester is required.")]
        [StringLength(50, ErrorMessage = "Semester cannot exceed 50 characters.")]
        public string Semester { get; set; }

        [Range(2020, 2100, ErrorMessage = "Please enter a valid academic year.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Day and Time are required.")]
        [StringLength(100, ErrorMessage = "Day and Time cannot exceed 100 characters.")]
        public string Day_Time { get; set; }

        [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
        public int Capacity { get; set; }

        [Range(0, 500, ErrorMessage = "Enrolled count cannot be negative.")]
        public int Enrolled_Count { get; set; }
        [Required(ErrorMessage = "Start Date is Required!")]
        public DateTime Start_Date { get; set; }
        [Required(ErrorMessage = "End Date is Required!")]
        public DateTime End_Date { get; set; }
        [Required(ErrorMessage = "Status Course is Required!")]
        public int StatusCoure { get; set; }
    }
}
