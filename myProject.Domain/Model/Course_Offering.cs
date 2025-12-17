using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Course_Offering
    {
        public Guid Id { get; set; }
        public Guid Course_Id { get; set; }
        [ForeignKey("Course_Id")]
        public Course? Course { get; set; }
        public Guid Instructor_Id { get; set; }
        [ForeignKey("Instructor_Id")]
        public Instructor? Instructor { get; set; }
        public Guid Class_Room_Id { get; set; }
        [ForeignKey("Class_Room_Id")]
        public Class_Room? Class_Room { get; set; }
        // الفصل الدراسي: (مثلاً "Fall", "Spring")
        [Required(ErrorMessage = "Semester is required.")]
        [StringLength(50, ErrorMessage = "Semester cannot exceed 50 characters.")]
        public string Semester { get; set; }
        // السنة: يجب أن تكون سنة منطقية (مثلاً بين 2020 و 2100)
        [Range(2020, 2100, ErrorMessage = "Please enter a valid academic year.")]
        public int Year { get; set; }
        // الوقت والأيام: (مثلاً "Mon-Wed 10:00 AM")
        [Required(ErrorMessage = "Day and Time are required.")]
        [StringLength(100, ErrorMessage = "Day and Time cannot exceed 100 characters.")]
        public string Day_Time { get; set; }
        // سعة الشُعبة: يجب أن تكون رقم موجب (على الأقل طالب واحد)
        [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
        public int Capacity { get; set; }
        // عدد المسجلين: يبدأ من 0 ولا يمكن أن يكون بالسالب
        [Range(0, 500, ErrorMessage = "Enrolled count cannot be negative.")]
        public int Enrolled_Count { get; set; }
        public DateTime Start_Date { get; set; }
        public DateTime End_Date { get; set; }
        public int StatusCoure { get; set; }
    }
}
