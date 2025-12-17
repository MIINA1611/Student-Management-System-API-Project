using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = Helper.Admin)]
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        public UserController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
        }
        [HttpGet("GetAllStudent")]
        public async Task<IActionResult> GetAllStudent()
        {
            var students = await _unitOfWork.Student.GetAll(wordInclude: "User");
            var studentDTOs = students.Select(s => new GetAllStudentsDTO
            {
                Id = s.Id,
                StudentName = $"{s.User?.Firstname} {s.User?.Lastname}",
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                UserId = s.UserId,
                Major_Id = s.Major_Id,
                Gpa = s.Gpa,
                Academic_Status = s.Academic_Status,
                Enrollment_Date = s.Enrollment_Date,
                OverallCreditsHours = s.OverallCreditsHours
            }).ToList();
            return Ok(studentDTOs);
        }
        [HttpGet("GetUserUsingId/{Id:guid}")]
        public async Task<IActionResult> GetUserUsingId(Guid Id)// Student ID
        {
            var user = await _unitOfWork.Student.GetBy(x => x.Id == Id, wordInclude: "User");
            if (user != null)
            {
                GetStudentDTO userDTO = new GetStudentDTO
                {
                    Id = user.Id,
                    UserId = user.UserId,
                    FirstName = user.User!.Firstname,
                    LastName = user.User.Lastname,
                    Email = user.User.Email,
                    PhoneNumber = user.User.PhoneNumber,
                    Major_Id = user.Major_Id,
                    Gpa = user.Gpa,
                    Academic_Status = user.Academic_Status,
                    Enrollment_Date = user.Enrollment_Date,
                    OverallCreditsHours = user.OverallCreditsHours
                };
                return Ok(userDTO);
            }
            return NotFound("User not found.");
        }
        [HttpPut("EditStudent")]
        public async Task<IActionResult> EditStudent([FromBody] GetStudentDTO studentDTO)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            var student = await _unitOfWork.Student.GetBy(x => x.Id == studentDTO.Id, wordInclude: "User");
            if (student != null)
            {
                student.Gpa = studentDTO.Gpa;
                student.Academic_Status = studentDTO.Academic_Status;
                student.Enrollment_Date = studentDTO.Enrollment_Date;
                student.OverallCreditsHours = studentDTO.OverallCreditsHours;
                // Update User details
                if (student.User != null)
                {
                    student.User.Firstname = studentDTO.FirstName;
                    student.User.Lastname = studentDTO.LastName;
                    student.User.Email = studentDTO.Email;
                    student.User.PhoneNumber = studentDTO.PhoneNumber;
                    // Update the user in UserManager
                    var result = await _userManager.UpdateAsync(student.User);
                    if (!result.Succeeded)
                    {
                        return BadRequest("Failed to update user information.");
                    }
                }
                _unitOfWork.Student.Update(student);
                await _unitOfWork.CompleteAsync();
                return Ok("Student updated successfully.");
            }
            return NotFound("Student not found.");
        }
        [HttpGet("GetAllInstructor")]
        public async Task<IActionResult> GetAllInstructor()
        {
            var instructors = await _unitOfWork.Instructor.GetAll(wordInclude: "User,Department");
            var instructorDTOs = instructors.Select(i => new GetAllInstructorDTO
            {
                Id = i.Id,
                FullName = $"{i.User?.Firstname} {i.User?.Lastname}",
                Email = i.User.Email,
                PhoneNumber = i.User.PhoneNumber,
                User_Id = i.User_Id,
                Departmnet_Id = i.Departmnet_Id,
                Office = i.Office,
                Title = i.Title

            }).ToList();
            return Ok(instructorDTOs);
        }

        [HttpGet("GetInstructorById/{Id:guid}")]
        public async Task<IActionResult> GetInstructorById(Guid Id)
        {
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.Id == Id, wordInclude: "User,Department");
            if (instructor != null)
            {
                GetInstructorDTO instructorDTO = new GetInstructorDTO
                {
                    Id = instructor.Id,
                    User_Id = instructor.User_Id,
                    FirstName = instructor.User!.Firstname,
                    LastName = instructor.User.Lastname,
                    Email = instructor.User.Email,
                    PhoneNumber = instructor.User.PhoneNumber,
                    Departmnet_Id = instructor.Departmnet_Id,
                    Office = instructor.Office,
                    Title = instructor.Title
                };
                return Ok(instructorDTO);
            }
            return NotFound("Instructor not found.");
        }

        [HttpPut("EditInstructor")]
        public async Task<IActionResult> EditInstructor([FromBody] GetInstructorDTO getInstructorDTO)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.Id == getInstructorDTO.Id, wordInclude: "User,Department");
            if (instructor != null)
            {
                instructor.Office = getInstructorDTO.Office;
                instructor.Title = getInstructorDTO.Title;
                // Update User details
                if (instructor.User != null)
                {
                    instructor.User.Firstname = getInstructorDTO.FirstName;
                    instructor.User.Lastname = getInstructorDTO.LastName;
                    instructor.User.Email = getInstructorDTO.Email;
                    instructor.User.PhoneNumber = getInstructorDTO.PhoneNumber;
                    // Update the user in UserManager
                    var result = await _userManager.UpdateAsync(instructor.User);
                    if (!result.Succeeded)
                    {
                        return BadRequest("Failed to update user information.");
                    }
                }
                _unitOfWork.Instructor.Update(instructor);
                await _unitOfWork.CompleteAsync();
                return Ok("Instructor updated successfully.");

            }
            return NotFound("Instructor not found.");
        }
        [HttpDelete("DeleteInstructor/{Id:guid}")]
        public async Task<IActionResult> DeleteInstructor(Guid Id)
        {
            var instructor = await _unitOfWork.Instructor.GetBy(x => x.Id == Id, wordInclude: "User,Department");
            if (instructor != null)
            {
                // First, delete the associated ApplicationUser
                if (instructor.User != null)
                {
                    var userDeletionResult = await _userManager.DeleteAsync(instructor.User);
                    if (!userDeletionResult.Succeeded)
                    {
                        return BadRequest("Failed to delete associated user.");
                    }
                }
                // Then, delete the Instructor entity
                _unitOfWork.Instructor.DeleteAlways(instructor);
                await _unitOfWork.CompleteAsync();
                return Ok("Instructor and associated user deleted successfully.");
            }
            else
            {
                return NotFound("Instructor not found.");
            }
        }
        [HttpDelete("DeleteStudent/{Id:guid}")]
        public async Task<IActionResult> DeleteStudent(Guid Id)
        {
            var student = await _unitOfWork.Student.GetBy(x => x.Id == Id, wordInclude: "User");
            if (student != null)
            {
                // First, delete the associated ApplicationUser
                if (student.User != null)
                {
                    var userDeletionResult = await _userManager.DeleteAsync(student.User);
                    if (!userDeletionResult.Succeeded)
                    {
                        return BadRequest("Failed to delete associated user.");
                    }
                }
                // Then, delete the Student entity
                _unitOfWork.Student.DeleteAlways(student);
                await _unitOfWork.CompleteAsync();
                return Ok("Student and associated user deleted successfully.");
            }
            else
            {
                return NotFound("Student not found.");
            }
        }
    }
}
