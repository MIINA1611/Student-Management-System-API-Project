using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Domain.Model;

namespace myProject.Infurastructure.DTO
{
    public class StudentScheduleDTO
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string InstructorName { get; set; }
        public string ClassRoom { get; set; }
        public string DayTime { get; set; } // السبت 10:00 ص مثلاً
        public string StartDate { get; set; }
        public int Status { get; set; } // مسجل، منسحب، إلخ
        public string Semester { get; set; }
        public int Year { get; set; }
    }
}
