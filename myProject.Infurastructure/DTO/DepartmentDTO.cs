using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class DepartmentDTO
    {
        public Guid Id { get; set; }
        // اسم القسم: إجباري، ولا يجب أن يكون طويلاً جداً
        [Required(ErrorMessage = "Department Name is required.")]
        [StringLength(100, ErrorMessage = "Department Name cannot exceed 100 characters.")]
        public string Name { get; set; }
        // كود القسم: (مثل CS, IT, IS) عادة يكون قصيراً جداً
        [Required(ErrorMessage = "Department Code is required.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Department Code must be between 2 and 20 characters.")]
        public string Code { get; set; }
    }
}
