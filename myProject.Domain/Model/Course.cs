using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Course
    {
        public Guid Id { get; set; }
        // اسم الكورس: إجباري ولا يزيد عن 100 حرف
        [Required(ErrorMessage = "Course Name is required.")]
        [StringLength(150, ErrorMessage = "Course Name cannot exceed 100 characters.")]
        public string Name { get; set; }
        // كود الكورس: إجباري (مثل CS101) ولا يزيد عن 20 حرف
        [Required(ErrorMessage = "Course Code is required.")]
        [StringLength(20, ErrorMessage = "Course Code cannot exceed 20 characters.")]
        public string Code { get; set; }
        public Guid Department_Id { get; set; }
        [ForeignKey("Department_Id")]
        public Department? Department { get; set; }
        // الساعات المعتمدة: يجب أن تكون رقم منطقي (مثلاً من 1 إلى 6 ساعات)
        [Range(1, 6, ErrorMessage = "Credits must be between 1 and 6.")]
        public int Credits { get; set; }
    }
}
