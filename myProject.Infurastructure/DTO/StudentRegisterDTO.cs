using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class StudentRegisterDTO
    {
       public NewStudent NewStudent { get; set; }
    }
    public class NewStudent
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        // ==========================
        // 1. First Name
        // ==========================

        // API Validation:
        // إذا لم يرسل الفرونت هذا الحقل، الـ API سيرد بـ Error 400 ورسالة الخطأ هذه
        [Required(ErrorMessage = "First Name is required.")]

        // تحديد الطول مهم جداً لأمان الداتابيز
        [StringLength(50, MinimumLength = 3, ErrorMessage = "First Name must be between 3 and 50 characters.")]

        // يضمن أن الاسم لا يحتوي على أرقام أو رموز
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First Name can only contain letters.")]
        public string Firstname { get; set; }
        // ==========================
        // 2. Last Name
        // ==========================

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(50, ErrorMessage = "Last Name cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last Name can only contain letters.")]
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        // ==========================
        // Password
        // ==========================
        [Required(ErrorMessage = "Password is required.")]
        // تحديد حد أدنى للباسورد (مثلاً 6 أو 8 حروف) لضمان الأمان
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]

        public string Password { get; set; }
        // ==========================
        // Confirm Password
        // ==========================
        [Required(ErrorMessage = "Confirm Password is required.")]

        // 🔥 هذا هو السطر الأهم 🔥
        // Compare: بتقارن القيمة اللي هنا بالقيمة اللي في الحقل اللي اسمه Password
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]

        [DataType(DataType.Password)]

        public string ConfirmPassword { get; set; }
        [Required]
        public Guid Major_Id { get; set; }
        // المعدل التراكمي (GPA): عادة يكون من 0.00 إلى 4.00 (أو 5.00 حسب نظام جامعتك)
        // (4, 2) معناها: الرقم كله 4 خانات، منهم 2 بعد العلامة
        // يعني يقدر يشيل لحد 99.99 (وده كافي جداً للـ GPA)
        [Column(TypeName = "decimal(4, 2)")]
        [Range(0.00, 4.00, ErrorMessage = "GPA must be between 0.00 and 4.00.")]
        public decimal? Gpa { get; set; }
        // الحالة الأكاديمية: (مثلاً: 1=منتظم، 2=منذر، 3=مفصول)
        public int? Academic_Status { get; set; }
        // تاريخ الالتحاق بالكلية
        [Required(ErrorMessage = "Enrollment Date is required.")]
        public DateTime Enrollment_Date { get; set; }
        public int? OverallCreditsHours { get; set; }
    }
}
