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
    public class GetAllStudentsDTO
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid Major_Id { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        // المعدل التراكمي (GPA): عادة يكون من 0.00 إلى 4.00 (أو 5.00 حسب نظام جامعتك)
        // (4, 2) معناها: الرقم كله 4 خانات، منهم 2 بعد العلامة
        // يعني يقدر يشيل لحد 99.99 (وده كافي جداً للـ GPA)
        [Column(TypeName = "decimal(4, 2)")]
        [Range(0.00, 4.00, ErrorMessage = "GPA must be between 0.00 and 4.00.")]
        public decimal Gpa { get; set; }
        // الحالة الأكاديمية: (مثلاً: 1=منتظم، 2=منذر، 3=مفصول)
        public int Academic_Status { get; set; }
        // تاريخ الالتحاق بالكلية
        [Required(ErrorMessage = "Enrollment Date is required.")]
        public DateTime Enrollment_Date { get; set; }
        public int? OverallCreditsHours { get; set; }
    }
}
