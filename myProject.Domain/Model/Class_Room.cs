using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Class_Room
    {
        public Guid Id { get; set; }
        // اسم القاعة: إجباري + حد أقصى للحروف
        [Required(ErrorMessage = "Class Name is required.")]
        [StringLength(100, ErrorMessage = "Class Name cannot exceed 100 characters.")]
        public string Name { get; set; }
        // السعة: يجب أن تكون رقماً منطقياً (مثلاً من 1 إلى 500 مقعد)
        [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
        public int? Capacity { get; set; }
        // الطابق: يقبل بالسالب (للبدروم) وبالموجب
        [Range(-10, 50, ErrorMessage = "Floor must be a valid number.")]
        public int? Floor { get; set; }
        // المبنى: إجباري
        [Required(ErrorMessage = "Building Name is required.")]
        [StringLength(100, ErrorMessage = "Building Name cannot exceed 100 characters.")]
        public string Building { get; set; }
        // النوع: (Lab, Lecture Hall, etc)
        [Required(ErrorMessage = "Type is required.")]
        [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters.")]
        public string Type { get; set; }
        public int IsAvailable { get; set; }
    }
}
