using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace myProject.Domain.Model
{
    public class ApplicationUser : IdentityUser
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
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int CurrentStatus { get; set; }

    }
}
