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
    public class EnrollmentDTO
    {
        public List<NewEnrollment>? Enrollments { get; set; }
        public NewEnrollment NewEnrollment { get; set; }
    }
    public class NewEnrollment
    {
        public Guid Id { get; set; }
        public Guid Student_Id { get; set; }
        public Guid CourseOffering_Id { get; set; }
        public string CourseOffering_Name { get; set; }
        // السنة: يجب أن تكون منطقية (مثلاً من 2020 إلى 2100)
        [Range(2025, 2100, ErrorMessage = "Please enter a valid year.")]
        public int Year { get; set; }
        // الدرجة: (مثل "A", "B+", "100") نص قصير جداً
        // جعلتها اختيارية (بدون Required) لأن الطالب قد يسجل المادة ولم يحصل على درجة بعد
        [StringLength(5, ErrorMessage = "Grade cannot exceed 5 characters.")]
        public string? Grade { get; set; }
        public int CurrentlyStatus { get; set; }
        // نسبة الحضور: (مثل "95%", "100%") نص قصير
        [StringLength(10, ErrorMessage = "Percentage text is too long.")]
        public string? Attendance_Percentage { get; set; }
        [Required(ErrorMessage = "Credits is Required")]
        public int CreditsOfSemster { get; set; }
        public int? AllCredits { get; set; }
    }
}
