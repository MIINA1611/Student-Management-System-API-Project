using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public CourseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("AllCourses")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> AllCourses()
        {
            var courses = await _unitOfWork.Course.GetAll(wordInclude: "Department");

            var results = courses.Select(c => new NewCourse
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Department_Id = c.Department_Id,
                Department_Name = c.Department?.Name,
                Credits = c.Credits
            }).ToList();

            CourseDTO courseDTO = new CourseDTO()
            {
                Courses = results
            };
            return Ok(courseDTO);
        }

        [HttpPost("AddCourse")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> AddCourse([FromBody] CourseDTO courseDTO)
        {
            if (ModelState.IsValid)
            {
                Course course = new Course()
                {
                    Id = Guid.NewGuid(),
                    Name = courseDTO.NewCourse.Name,
                    Code = courseDTO.NewCourse.Code,
                    Department_Id = courseDTO.NewCourse.Department_Id,
                    Credits = courseDTO.NewCourse.Credits
                };
                await _unitOfWork.Course.AddAsync(course);
                await _unitOfWork.CompleteAsync();
                return Ok("Course Created Successfully!");
            }
            return BadRequest(ModelState);
        }

        [HttpGet("GetCourseByIdForEdit/{Id:guid}")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> GetCourseByIdForEdit(Guid Id)
        {
            var course = await _unitOfWork.Course.GetBy(x => x.Id == Id, wordInclude: "Department");
            if (course != null)
            {
                CourseDTO courseDTO = new CourseDTO()
                {
                    NewCourse = new NewCourse()
                    {
                        Id = course.Id,
                        Name = course.Name,
                        Code = course.Code,
                        Department_Id = course.Department_Id,
                        Department_Name= course.Department?.Name,
                        Credits = course.Credits
                    }
                };
                return Ok(courseDTO);
            }
            return NotFound();
        }
        [HttpPut("EditCourse")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> EditCourse([FromBody] CourseDTO courseDTO, Guid Id)
        {
            if (ModelState.IsValid)
            {
                var course = await _unitOfWork.Course.GetBy(x => x.Id == Id, wordInclude: "Department");
                if (course != null)
                {
                    course.Name = courseDTO.NewCourse.Name;
                    course.Code = courseDTO.NewCourse.Code;
                    course.Department_Id = courseDTO.NewCourse.Department_Id;
                    course.Credits = courseDTO.NewCourse.Credits;
                    _unitOfWork.Course.Update(course);
                    await _unitOfWork.CompleteAsync();
                    return Ok("Course Updated Successfully!");
                }
                return NotFound();
            }
            return BadRequest(ModelState);
        }
        [HttpDelete("DeleteCourse/{Id:guid}")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> DeleteCourse(Guid Id)
        {
            var course = await _unitOfWork.Course.GetBy(x => x.Id == Id);
            if (course != null)
            {
                _unitOfWork.Course.DeleteAlways(course);
                await _unitOfWork.CompleteAsync();
                return Ok("Course Deleted Successfully!");
            }
            return NotFound();
        }
        [HttpGet("SearchCourse")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> SearchCourse(string name)
        {
            var courses = await _unitOfWork.Course.GetAll(x => x.Name.Contains(name), wordInclude:"Department");
            if (courses != null && courses.Any())
            {
                var results = courses.Select(c => new NewCourse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Department_Id = c.Department_Id,
                    Credits = c.Credits
                }).ToList();

                CourseDTO courseDTO = new CourseDTO()
                {
                    Courses= results
                };
                return Ok(courseDTO);
            }
            return NotFound();
        }
        [HttpPost("CreateCourseOffering")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> CreateCourseOffering([FromBody] CourseOfferingDTO courseOfferingDTO)
        {
            if(ModelState.IsValid)
            {
                Course_Offering course_Offering = new Course_Offering()
                {
                    Id = Guid.NewGuid(),
                    Course_Id = courseOfferingDTO.NewCourseOffering.Course_Id,
                    Instructor_Id = courseOfferingDTO.NewCourseOffering.Instructor_Id,
                    Class_Room_Id = courseOfferingDTO.NewCourseOffering.Class_Room_Id,
                    Semester = courseOfferingDTO.NewCourseOffering.Semester,
                    Year = courseOfferingDTO.NewCourseOffering.Year,
                    Day_Time = courseOfferingDTO.NewCourseOffering.Day_Time,
                    Capacity = courseOfferingDTO.NewCourseOffering.Capacity,
                    Enrolled_Count = courseOfferingDTO.NewCourseOffering.Enrolled_Count,
                    Start_Date = courseOfferingDTO.NewCourseOffering.Start_Date,
                    End_Date = courseOfferingDTO.NewCourseOffering.End_Date,
                    StatusCoure = courseOfferingDTO.NewCourseOffering.StatusCoure
                };
                await _unitOfWork.Course_Offering.AddAsync(course_Offering);
                await _unitOfWork.CompleteAsync();
                return Ok("Course Offering Created Successfully!");
            }
            return BadRequest(ModelState);
        }
        [HttpGet("GetAllCourseOfferings")]
        [Authorize(Roles = $"{Helper.Admin},{Helper.Instructor}")]
        public async Task<IActionResult> GetAllCourseOfferings()
        {
            var courseOfferings = await _unitOfWork.Course_Offering.GetAll(wordInclude: "Instructor.User,Class_Room,Course");
            var results = courseOfferings.Select(x=> new NewCourseOfferingDTO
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
        [HttpPost("ClosedAndOpenCourse/{Id:guid}")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> ClosedAndOpenCourse(Guid Id)
        {
            var courseOffering = await _unitOfWork.Course_Offering.GetBy(x => x.Id == Id);
            if(courseOffering != null)
            {
                if (courseOffering.StatusCoure == 1)
                {
                    courseOffering.StatusCoure = (int)Helper.StatusOfCourseOffering.Closed; // Close the course
                }
                else
                {
                    courseOffering.StatusCoure = (int)Helper.StatusOfCourseOffering.Open; // Open the course
                }
                _unitOfWork.Course_Offering.Update(courseOffering);
                await _unitOfWork.CompleteAsync();
                return Ok("Course Offering Status Updated Successfully!");
            }
            return NotFound();
        }
        [HttpGet("GetCourseOffering/{Id:guid}")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> GetCourseOffering(Guid Id)
        {
            var courseOffering = await _unitOfWork.Course_Offering.GetBy(x => x.Id == Id, wordInclude: "Instructor.User,Class_Room,Course");
            if (courseOffering != null)
            {
                CourseOfferingDTO courseOfferingDTO = new CourseOfferingDTO()
                {
                    NewCourseOffering = new NewCourseOfferingDTO()
                    {
                        Id = courseOffering.Id,
                        Course_Id = courseOffering.Course_Id,
                        Instructor_Id = courseOffering.Instructor_Id,
                        Class_Room_Id = courseOffering.Class_Room_Id,
                        CourseName= courseOffering.Course?.Name,
                        InstructorName = courseOffering.Instructor?.User?.Firstname + " " + courseOffering.Instructor?.User?.Lastname,
                        Class_RoomName= courseOffering.Class_Room?.Name,
                        Semester = courseOffering.Semester,
                        Year = courseOffering.Year,
                        Day_Time = courseOffering.Day_Time,
                        Capacity = courseOffering.Capacity,
                        Enrolled_Count = courseOffering.Enrolled_Count,
                        Start_Date = courseOffering.Start_Date,
                        End_Date = courseOffering.End_Date,
                        StatusCoure = courseOffering.StatusCoure
                    }
                };
                return Ok(courseOfferingDTO);
            }
            return NotFound();
        }
        [HttpPut("EditCourseOffering/{Id:guid}")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> EditCourseOffering([FromBody] CourseOfferingDTO courseOfferingDTO, Guid Id)
        {
            if (ModelState.IsValid)
            {
                var courseOffering = await _unitOfWork.Course_Offering.GetBy(x => x.Id == Id, wordInclude: "Instructor.User,Class_Room,Course");
                if (courseOffering != null)
                {
                    courseOffering.Course_Id = courseOfferingDTO.NewCourseOffering.Course_Id;
                    courseOffering.Instructor_Id = courseOfferingDTO.NewCourseOffering.Instructor_Id;
                    courseOffering.Class_Room_Id = courseOfferingDTO.NewCourseOffering.Class_Room_Id;
                    courseOffering.Semester = courseOfferingDTO.NewCourseOffering.Semester;
                    courseOffering.Year = courseOfferingDTO.NewCourseOffering.Year;
                    courseOffering.Day_Time = courseOfferingDTO.NewCourseOffering.Day_Time;
                    courseOffering.Capacity = courseOfferingDTO.NewCourseOffering.Capacity;
                    courseOffering.Enrolled_Count = courseOfferingDTO.NewCourseOffering.Enrolled_Count;
                    courseOffering.Start_Date = courseOfferingDTO.NewCourseOffering.Start_Date;
                    courseOffering.End_Date = courseOfferingDTO.NewCourseOffering.End_Date;
                    courseOffering.StatusCoure = courseOfferingDTO.NewCourseOffering.StatusCoure;
                    _unitOfWork.Course_Offering.Update(courseOffering);
                    await _unitOfWork.CompleteAsync();
                    return Ok("Course Offering Updated Successfully!");
                }
                return NotFound();
            }
            return BadRequest(ModelState);
        }
        [HttpGet("SearchCourseOffering")]
        [Authorize(Roles = $"{Helper.Admin},{Helper.Student}")]
        public async Task<IActionResult> SearchCourseOffering(string name)
        {
            var CourseOffering = await _unitOfWork.Course_Offering.GetAll(x => x.Course.Name.Contains(name) || x.Class_Room.Name.Contains(name) || x.Instructor.User.Firstname.Contains(name) || x.Instructor.User.Lastname.Contains(name)  , wordInclude: "Instructor.User,Class_Room,Course");
            if (CourseOffering != null && CourseOffering.Any())
            {
                var results = CourseOffering.Select(x => new NewCourseOfferingDTO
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
                CourseOfferingDTO courseOfferingDTO = new CourseOfferingDTO()
                {
                    CourseOfferings = results
                };
                return Ok(courseOfferingDTO);
            }
            return NotFound();
        }
    }
}