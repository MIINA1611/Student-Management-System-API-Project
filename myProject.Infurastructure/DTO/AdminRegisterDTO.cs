using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class AdminRegisterDTO
    {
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
        // 1. يمنع ترك الحقل فارغاً
        [Required(ErrorMessage = "Email is required.")]

        // 2. يتأكد إن الصيغة صحيحة (فيه @ و نقطة ونهاية منطقية)
        [EmailAddress(ErrorMessage = "Invalid Email Address format.")]

        // 3. (اختياري) تحديد أقصى طول مطابق لقواعد بيانات Identity
        [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]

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
    }
}
