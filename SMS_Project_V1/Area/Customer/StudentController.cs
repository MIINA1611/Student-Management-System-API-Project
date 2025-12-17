using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Customer
{
    [Route("api/customer/[controller]")]
    [ApiController]
    [Authorize(Roles = Helper.Student)]
    public class StudentController : ControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;
        public StudentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("StudentDashboard")]
        public async Task<IActionResult> StudentDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _unitOfWork.Student.GetBy(x => x.UserId == userId, wordInclude: "Major,User");
            if (student != null)
            {
                StudentInfoDTO studentInfoDTO = new StudentInfoDTO
                {
                    Id = student.Id,
                    Major_Id = student.Major_Id,
                    Major_Name = student.Major?.Name,
                    FullName = $"{student.User?.Firstname} {student.User?.Lastname}",
                    Email = student.User!.Email,
                    PhoneNumber = student.User!.PhoneNumber,
                    Gpa = student.Gpa,
                    Academic_Status = student.Academic_Status,
                    Enrollment_Date = student.Enrollment_Date,
                    OverallCreditsHours = student.OverallCreditsHours
                };
                return Ok(studentInfoDTO);
            }
            return NotFound("Student not found.");
        }
        [HttpGet("StudentSchedule")]
        public async Task<IActionResult> StudentSchedule()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _unitOfWork.Student.GetBy(x => x.UserId == userId);
            if (student != null)
            {
                List<Enrollment> schedule = await _unitOfWork.Enrollment.GetAll(x => x.Student_Id == student.Id, wordInclude: "Course,Student,Course_Offering.Instructor.User,Course_Offering.Course,Course_Offering.Class_Room");
                var results = schedule.Select(enrollment => new StudentScheduleDTO
                {
                    CourseName = enrollment.Course_Offering?.Course?.Name ?? "Unknown Course",
                    CourseCode = enrollment.Course_Offering?.Course?.Code ?? "N/A",
                    InstructorName = enrollment.Course_Offering?.Instructor != null ? $"{enrollment.Course_Offering.Instructor.User!.Firstname} {enrollment.Course_Offering.Instructor.User!.Lastname}" : "N/A",
                    ClassRoom = enrollment.Course_Offering?.Class_Room != null ? enrollment.Course_Offering.Class_Room.Name : "N/A",
                    DayTime = enrollment.Course_Offering?.Day_Time,
                    Semester = enrollment.Course_Offering?.Semester,
                    Year = enrollment.Course_Offering != null ? enrollment.Course_Offering.Year : 0,
                    StartDate = enrollment.Course_Offering != null ? enrollment.Course_Offering.Start_Date.ToString("yyyy-MM-dd") : "N/A",
                    Status = enrollment.Course_Offering.StatusCoure,
                }).ToList();
                return Ok(results); // Placeholder
            }
            return NotFound("Schedule not found.");
        }
        [HttpGet("GetStudentNotifications")]
        public async Task<IActionResult> GetStudentNotifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _unitOfWork.Student.GetBy(x => x.UserId == userId);
            if (student == null)
            {
                return NotFound("Student not found.");
            }
            var notifications = await _unitOfWork.Notification.GetAll(x => x.Student_Id == student.Id);
            return Ok(notifications);
        }

        [HttpGet("GetMyAttendance")]
        public async Task<IActionResult> GetMyAttendance()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _unitOfWork.Student.GetBy(x => x.UserId == userId);

            if (student == null) return NotFound("Student not found.");

            var enrollments = await _unitOfWork.Enrollment.GetAll(
                x => x.Student_Id == student.Id,
                wordInclude: "Course_Offering.Course"
            );

            var result = enrollments.Select(e => new StudentAttendanceSummaryDTO
            {
                CourseName = e.Course_Offering?.Course?.Name ?? "Unknown Course",
                CourseCode = e.Course_Offering?.Course?.Code ?? "N/A",

                Percentage = !string.IsNullOrEmpty(e.Attendance_Percentage) ? e.Attendance_Percentage : "0%"
            }).ToList();

            return Ok(result);
        }
    }
}
