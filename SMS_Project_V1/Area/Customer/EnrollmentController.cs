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
    public class EnrollmentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public EnrollmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("GetAllCourseOfferingsForStudent")]
        public async Task<IActionResult> GetAllCourseOfferingsForStudent()
        {
            var courseOfferings = await _unitOfWork.Course_Offering.GetAll(x=>x.StatusCoure!= (int)Helper.StatusOfCourseOffering.Closed,wordInclude: "Instructor.User,Class_Room,Course");
            var results = courseOfferings.Select(x => new NewCourseOfferingDTO
            {
                Id = x.Id,
                Course_Id = x.Course_Id,
                Instructor_Id = x.Instructor_Id,
                Class_Room_Id = x.Class_Room_Id,
                CourseName = x.Course?.Name,
                InstructorName = x.Instructor?.User?.Firstname + " " + x.Instructor?.User?.Lastname,
                Class_RoomName = x.Class_Room?.Name,
                Semester = x.Semester,
                Year = x.Year,
                Day_Time = x.Day_Time,
                Capacity = x.Capacity,
                Enrolled_Count = x.Enrolled_Count,
                Start_Date = x.Start_Date,
                End_Date = x.End_Date,
                StatusCoure = x.StatusCoure
            }).ToList();

            CourseOfferingDTO courseOfferingsDTO = new CourseOfferingDTO()
            {
                CourseOfferings = results
            };
            return Ok(courseOfferingsDTO);
        }
        [HttpPost("RegisterCourse/{Id:guid}")]
        public async Task<IActionResult> RegisterCourse(Guid Id)//===> This Id is CourseOffering Id
        {
            int totalCredits = 0;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var Student = await _unitOfWork.Student.GetBy(x => x.UserId == userId);
            var EnrollmentExists = await _unitOfWork.Enrollment.GetAll(x => x.Student_Id == Student.Id, wordInclude: "Course_Offering");
            var Course_Offering = await _unitOfWork.Course_Offering.GetBy(x=>x.Id == Id);

            if (EnrollmentExists != null)
            {
                foreach (var enroll in EnrollmentExists)
                {
                    totalCredits += enroll.CreditsOfSemster;
                }
                if (totalCredits == 18)
                {
                    return BadRequest("You have reached the maximum credit limit of 18 for this semester.");
                }
                else
                {
                    Enrollment enrollment = new Enrollment()
                    {
                        Id = Guid.NewGuid(),
                        Student_Id = Student.Id,
                        CourseOffering_Id = Course_Offering.Id,
                        Year = Course_Offering.Year,
                        CurrentlyStatus = 1, // Assuming 1 means 'enrolled'
                        CreditsOfSemster = 3
                    };
                    await _unitOfWork.Enrollment.AddAsync(enrollment);
                    await _unitOfWork.CompleteAsync();
                    return Ok("Course registered successfully.");
                }
            }
            else
            {
                Enrollment enrollment = new Enrollment()
                {
                    Id = Guid.NewGuid(),
                    Student_Id = Student.Id,
                    CourseOffering_Id = Course_Offering.Id,
                    Year = Course_Offering.Year,
                    CurrentlyStatus = 1, // Assuming 1 means 'enrolled'
                    CreditsOfSemster = 3
                };
                await _unitOfWork.Enrollment.AddAsync(enrollment);
                await _unitOfWork.CompleteAsync();
                return Ok("Course registered successfully.");
            }
        }
        [HttpGet("GetAllEnrollments")]
        public async Task<IActionResult> GetAllEnrollments()
        {
            int totalCredits = 0;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var Student = await _unitOfWork.Student.GetBy(x => x.UserId == userId);
            var enrollments = await _unitOfWork.Enrollment.GetAll(x => x.Student_Id == Student.Id, wordInclude: "Course_Offering,Course_Offering.Course");
            foreach(var enroll in enrollments)
            {
                totalCredits += enroll.CreditsOfSemster;
            }
            var EnrollmentDTOs = enrollments.Select(e => new NewEnrollment
            {
                Id = e.Id,
                CourseOffering_Name = e.Course_Offering?.Course?.Name,
                Year = e.Year,
                Grade = e.Grade,
                CurrentlyStatus = e.CurrentlyStatus,
                Attendance_Percentage = e.Attendance_Percentage,
                CreditsOfSemster = e.CreditsOfSemster,
                AllCredits = totalCredits
            }).ToList();
            return Ok(EnrollmentDTOs);
        }
        [HttpDelete("DeleteRegisterdCourse/{Id:guid}")]
        public async Task<IActionResult> DeleteRegisterdCourse(Guid Id)
        {
            var enrollment = await _unitOfWork.Enrollment.GetBy(x => x.Id == Id);
            if (enrollment == null)
            {
                return NotFound("Enrollment not found.");
            }
            _unitOfWork.Enrollment.DeleteAlways(enrollment);
            await _unitOfWork.CompleteAsync();
            return Ok("Enrollment deleted successfully.");
        }

    }
}
