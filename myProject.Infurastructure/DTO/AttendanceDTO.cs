using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class AttendanceDTO
    {
        public Guid Id { get; set; }
        public Guid Course_Id { get; set; }
        public Guid Student_Id { get; set; }
        public Guid EnrollmentId { get; set; }
        public string? CourseName { get; set; }
        public string? StudentName { get; set; }
        public string? InstructorName { get; set; }
    }
}
