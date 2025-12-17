using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Helper
    {
        public enum CurrentlyStatusOfUser
        {
            Inactive = 0,
            Active = 1,
            Suspended = 2,
            Deleted = 3
        }
        public enum CurrentlyStatusOfAttendance
        {
            Absent = 0,
            Present = 1,
            Excused = 2,
        }

        public enum Class_RoomAvailable
        {
            Unavailable = 0,
            Available = 1
        }
        public enum EnrollmentStatus
        {
            NotEnrolled = 0,
            Enrolled = 1,
            Completed = 2,
            Dropped = 3
        }
        public enum Is_ReadNotification
        {
            Unread = 0,
            Read = 1
        }
        public enum AlertTypeOfNotification
        {
            Success = 1,  // Green
            Critical= 2,  // Red
        }
        public enum AcadiemicStatus
        {
            Regular = 1, //منتظم
            Probation = 2, //منذر
            Suspended = 3 //مفصول
        }
        public enum StatusOfCourseOffering
        {
            Open = 1, //مفتوحة
            Closed = 0, //مغلقة
        }
        public const string Admin= "Admin";
        public const string Instructor = "Instructor";
        public const string Student = "Student";
    }
}
