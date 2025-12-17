using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class QuickAttendanceDTO
    {
        [Required]
        public Guid EnrollmentId { get; set; } // مفتاح الطالب في المادة دي

        [Required]
        public int Status { get; set; } // 1=Present, 2=Absent
    }
}
