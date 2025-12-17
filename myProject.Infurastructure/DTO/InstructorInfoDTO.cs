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
    public class InstructorInfoDTO
    {
        public Guid Id { get; set; }
        public string User_Id { get; set; }
        public Guid Departmnet_Id { get; set; }
        public string? Departmnet_Name { get; set; }
        // المكتب: (مثلاً "Room 305", "Building A")
        [Required(ErrorMessage = "Office location is required.")]
        [StringLength(50, ErrorMessage = "Office location cannot exceed 50 characters.")]
        public string Office { get; set; }
        // اللقب: (مثلاً "Professor", "Dr.", "Assistant")
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50, ErrorMessage = "Title cannot exceed 50 characters.")]
        public string Title { get; set; }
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
    }
}
