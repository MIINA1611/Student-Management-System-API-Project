using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Attendance
    {
        public Guid Id { get; set; }
        public Guid Enrollment_Id { get; set; }
        [ForeignKey("Enrollment_Id")]
        public Enrollment? Enrollment { get; set; }
        // 1. التاريخ (Date)
        [Required(ErrorMessage = "Date is required.")]
        public DateTime Date { get; set; }
        public int Currently_Status_Of_Attendance { get; set; }
        // 3. الملاحظات (Notes)
        // هذا الحقل اختياري، لكن يجب وضع حد أقصى للحماية
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
        public Guid Instructor_Id { get; set; }
        [ForeignKey("Instructor_Id")]
        public Instructor? Instructor { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }

    }
}
