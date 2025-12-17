using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Customer
{
    [Route("api/customer/[controller]")]
    [ApiController]
    [Authorize(Roles = Helper.Instructor)]
    public class InstructorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public InstructorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("InstructorInfo")]
        public async Task<IActionResult> InstructorInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId, wordInclude: "Department,User");
            if (instructor == null)
            {
                return NotFound("Instructor not found.");
            }
            var instructorDTO = new InstructorInfoDTO
            {
                Id = instructor.Id,
                User_Id = instructor.User_Id,
                Departmnet_Id = instructor.Departmnet_Id,
                Departmnet_Name = instructor.Department?.Name,
                Office = instructor.Office,
                Title = instructor.Title,
                Firstname = instructor.User?.Firstname,
                Lastname = instructor.User?.Lastname,
                Email = instructor.User?.Email,
                PhoneNumber = instructor.User?.PhoneNumber
            };
            return Ok(instructorDTO);
        }
        [HttpGet("SchedulingOfInstructor")]
        public async Task<IActionResult> SchedulingOfInstructor()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId);
            if (instructor == null)
            {
                return NotFound("Instructor not found.");
            }
            var schedule = await _unitOfWork.Course_Offering.GetAll(x => x.Instructor_Id == instructor.Id, wordInclude: "Course,Class_Room");
            var scheduleDTOs = schedule.Select(s => new NewCourseOfferingDTO
            {
                Id = s.Id,
                CourseName = s.Course?.Name,
                Class_RoomName = s.Class_Room?.Name,
                Semester = s.Semester,
                Year = s.Year,
                Day_Time = s.Day_Time,
                Capacity = s.Capacity,
                Enrolled_Count = s.Enrolled_Count,
                Start_Date = s.Start_Date,
                End_Date = s.End_Date,
                StatusCoure = s.StatusCoure
            }).ToList();
            return Ok(scheduleDTOs);
        }
        [HttpGet("AllCourses")]
        public async Task<IActionResult> AllCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId);
            var courses = await _unitOfWork.Course_Offering.GetAll(x => x.Instructor_Id == instructor.Id, wordInclude: "Course,Class_Room");
            return Ok(courses);
        }
        [HttpGet("AllStudentRegistred/{Id:guid}")]
        public async Task<IActionResult> AllStudentRegistred(Guid Id)//==> Id Of CourseOffering
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId);
            var Enrollments = await _unitOfWork.Enrollment.GetAll(x => x.Course_Offering.Instructor_Id == instructor.Id && x.CourseOffering_Id == Id, wordInclude: "Student.User,Course_Offering.Instructor,Course");
            var enrollmentDTOs = Enrollments.Select(e => new AttendanceDTO
            {
                Id = e.Id,
                Student_Id = e.Student_Id,
                StudentName = e.Student?.User != null ? $"{e.Student.User.Firstname} {e.Student.User.Lastname}" : null,
                Course_Id = e.CourseOffering_Id,
                CourseName = e.Course_Offering?.Course?.Name,
                EnrollmentId=e.Id
            }).ToList();
            return Ok(enrollmentDTOs);
        }
        [HttpPost("MarkAttendance")]
        public async Task<IActionResult> MarkAttendance([FromBody] QuickAttendanceDTO model)
        {
            // 1. هات الـ Enrollment وتأكد إنه موجود
            var enrollment = await _unitOfWork.Enrollment.GetBy(
                x => x.Id == model.EnrollmentId,
                wordInclude: "Course_Offering"
            );

            if (enrollment == null) return NotFound("Student record not found.");

            // 2. (Security) تأكد إن الدكتور اللي فاتح هو صاحب المادة
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId);

            if (enrollment.Course_Offering.Instructor_Id != instructor.Id)
                return Unauthorized("You are not authorized to mark attendance for this class.");

            // 3. اللوجيك الذكي: هل تم تسجيل غياب للطالب ده "النهاردة"؟
            var today = DateTime.Today;

            var existingRecord = await _unitOfWork.Attendance.GetBy(
                x => x.Enrollment_Id == model.EnrollmentId && x.Date.Date == today
            );

            if (existingRecord != null)
            {
                // 🔄 لو موجود: نعدل الحالة
                existingRecord.Currently_Status_Of_Attendance = model.Status;
                existingRecord.Updated_At = DateTime.UtcNow;
                _unitOfWork.Attendance.Update(existingRecord);
                await _unitOfWork.CompleteAsync(); // لازم نحفظ الأول عشان الحسبة تطلع صح

                // 🔥🔥 الخطوة الجديدة: تحديث النسبة المئوية 🔥🔥
                await UpdateEnrollmentPercentage(model.EnrollmentId);

                return Ok(new { Message = "Attendance Updated", Status = model.Status });
            }
            else
            {
                // 🆕 لو مش موجود: نكريت واحد جديد
                var attendance = new Attendance
                {
                    Id = Guid.NewGuid(),
                    Enrollment_Id = model.EnrollmentId,
                    Instructor_Id = instructor.Id,
                    Date = DateTime.UtcNow,
                    Currently_Status_Of_Attendance = model.Status,
                    Created_At = DateTime.UtcNow,
                    Updated_At = DateTime.UtcNow
                };

                await _unitOfWork.Attendance.AddAsync(attendance);
                await _unitOfWork.CompleteAsync(); // لازم نحفظ الأول عشان الحسبة تطلع صح

                // 🔥🔥 الخطوة الجديدة: تحديث النسبة المئوية 🔥🔥
                await UpdateEnrollmentPercentage(model.EnrollmentId);

                return Ok(new { Message = "Attendance Recorded", Status = model.Status });
            }
        }
        private async Task UpdateEnrollmentPercentage(Guid enrollmentId)
        {
            // 1. هات كل سجلات الغياب للطالب ده في المادة دي
            var attendanceRecords = await _unitOfWork.Attendance.GetAll(x => x.Enrollment_Id == enrollmentId);

            // 2. إجمالي المحاضرات (المقام)
            int totalLectures = attendanceRecords.Count();

            // لو مفيش محاضرات لسه، مفيش داعي نكمل
            if (totalLectures == 0) return;

            // 3. عدد مرات الحضور (البسط) - بافتراض رقم 1 هو Present
            int presentCount = attendanceRecords.Count(x => x.Currently_Status_Of_Attendance == 1);

            // 4. حساب النسبة المئوية
            double percentageValue = ((double)presentCount / totalLectures) * 100;

            // 5. تحديث جدول الـ Enrollment
            var enrollment = await _unitOfWork.Enrollment.GetBy(x => x.Id == enrollmentId);
            if (enrollment != null)
            {
                // بنقرب لأقرب رقم عشري ونحولها لنص "85.5%"
                enrollment.Attendance_Percentage = $"{Math.Round(percentageValue, 1)}%";

                _unitOfWork.Enrollment.Update(enrollment);
                await _unitOfWork.CompleteAsync();
            }
        }
        [HttpPost("SendNotification")]
        public async Task<IActionResult> SendNotification(NotificationDTO model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.User_Id == userId);
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                Student_Id = model.Student_Id,
                Course_Id = model.Course_Id,
                Instructor_Id = instructor.Id,
                Type_Alert = model.Type_Alert,
                Message = model.Message,
                Created_At = DateTime.UtcNow,
            };
            await _unitOfWork.Notification.AddAsync(notification);
            await _unitOfWork.CompleteAsync();
            return Ok(new { Message = "Notification sent successfully." });
        }
    }
}