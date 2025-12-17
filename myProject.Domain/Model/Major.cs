using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Major
    {
        public Guid Id { get; set; }
        // اسم التخصص: إجباري (مثل "Computer Science")
        [Required(ErrorMessage = "Major Name is required.")]
        [StringLength(100, ErrorMessage = "Major Name cannot exceed 100 characters.")]
        public string Name { get; set; }
        // كود التخصص: (مثل "CS", "SE")
        [Required(ErrorMessage = "Major Code is required.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Code must be between 2 and 20 characters.")]
        public string Code { get; set; }
        public Guid DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
        // الساعات المطلوبة للتخرج: (مثلاً 120 إلى 160 ساعة)
        [Range(0, 250, ErrorMessage = "Credits Required must be a valid number (0-250).")]
        public int Credits_Required { get; set; }
    }
}
