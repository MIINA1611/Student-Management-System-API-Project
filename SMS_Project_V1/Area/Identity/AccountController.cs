using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.IdentityModel.Tokens;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Identity
{
    [Route("api/identity/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration; // 1. ضيف دي
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager, IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }
        [HttpPost("RegisterStudent")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> RegisterStudent([FromBody]StudentRegisterDTO registerDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

                var user = new ApplicationUser
                {
                    UserName = registerDTO.NewStudent.Email,
                    Email = registerDTO.NewStudent.Email,
                    Firstname = registerDTO.NewStudent.Firstname,
                    Lastname = registerDTO.NewStudent.Lastname,
                    PhoneNumber = registerDTO.NewStudent.PhoneNumber,
                    CurrentStatus = 1 // Active status
                };
                var result = await _userManager.CreateAsync(user, registerDTO.NewStudent.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return BadRequest(ModelState);
                }
                var resRole = await _userManager.AddToRoleAsync(user, Helper.Student);
                if (!resRole.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return BadRequest(resRole.Errors);
                }
                try { 
                Student student = new Student
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Academic_Status = registerDTO.NewStudent.Academic_Status ?? (int)Helper.AcadiemicStatus.Regular,
                    Enrollment_Date = registerDTO.NewStudent.Enrollment_Date,
                    Gpa = registerDTO.NewStudent.Gpa ?? 0,
                    Major_Id = registerDTO.NewStudent.Major_Id,
                    OverallCreditsHours = registerDTO.NewStudent.OverallCreditsHours ?? 0
                };
                await _unitOfWork.Student.AddAsync(student);
                await _unitOfWork.CompleteAsync();
                return Ok(new { Message = "The User is Regesterd Successfully", User_Id = user.Id });
                }
                catch(Exception ex)
                {
                    // Rollback: delete the created user if student creation fails
                    await _userManager.DeleteAsync(user);
                    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                }
        }

        [HttpGet("GetAllMajors")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> GetAllMajors()
        {
            var Majors = await _unitOfWork.Major.GetAll();

            var NameAndIdMajors = Majors.Select(m => new
            {
                m.Id,
                m.Name
            });
            return Ok(NameAndIdMajors);
        }
        [HttpPost("InstructorRegister")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> InstructorRegister(InstructorRegisterDTO instructorRegisterDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = new ApplicationUser
            {
                UserName = instructorRegisterDTO.NewInstructor.Email,
                Email = instructorRegisterDTO.NewInstructor.Email,
                Firstname = instructorRegisterDTO.NewInstructor.Firstname,
                Lastname = instructorRegisterDTO.NewInstructor.Lastname,
                PhoneNumber = instructorRegisterDTO.NewInstructor.PhoneNumber,
                CurrentStatus = 1 // Active status
            };
            var result = await _userManager.CreateAsync(user, instructorRegisterDTO.NewInstructor.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return BadRequest(ModelState);
            }
            var resRole = await _userManager.AddToRoleAsync(user, Helper.Instructor);
            if (!resRole.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(resRole.Errors);
            }
            try
            {
                Instructor instructor = new Instructor
                {
                    Id = Guid.NewGuid(),
                    User_Id = user.Id,
                    Departmnet_Id = instructorRegisterDTO.NewInstructor.Departmnet_Id,
                    Office = instructorRegisterDTO.NewInstructor.Office,
                    Title = instructorRegisterDTO.NewInstructor.Title
                };
                await _unitOfWork.Instructor.AddAsync(instructor);
                await _unitOfWork.CompleteAsync();
                return Ok(new { Message = "The User is Regesterd Successfully", User_Id = user.Id});
            }
            catch (Exception ex)
            {
                // Rollback: delete the created user if instructor creation fails
                await _userManager.DeleteAsync(user);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetAllDepartments")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _unitOfWork.Department.GetAll();
            var NameAndIdDepartments = departments.Select(d => new
            {
                d.Id,
                d.Name
            });
            return Ok(NameAndIdDepartments);
        }
        [HttpPost("AdminRegister")]
        [Authorize(Roles = Helper.Admin)]
        public async Task<IActionResult> AdminRegister([FromBody] AdminRegisterDTO adminRegisterDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = new ApplicationUser
            {
                UserName = adminRegisterDTO.Email,
                Email = adminRegisterDTO.Email,
                Firstname = adminRegisterDTO.Firstname,
                Lastname = adminRegisterDTO.Lastname,
                PhoneNumber = adminRegisterDTO.PhoneNumber,
                CurrentStatus = 1 // Active status
            };
            var result = await _userManager.CreateAsync(user, adminRegisterDTO.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return BadRequest(ModelState);
            }
            var resRole = await _userManager.AddToRoleAsync(user, Helper.Admin);
            if (!resRole.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(resRole.Errors);
            }
            return Ok(new { Message = "The User is Regesterd Successfully", User_Id = user.Id });
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDTO DTOUser) // ضيفنا [FromBody]
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(DTOUser.Email);
                if (user != null)
                {
                    var checkpass = await _userManager.CheckPasswordAsync(user, DTOUser.Password);

                    if (checkpass == true)
                    {
                        // 1. تجهيز الكليمز الأساسية
                        List<Claim> UserClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id), // الـ ID
                    new Claim(ClaimTypes.Name, user.UserName),     // الاسم
                    new Claim(ClaimTypes.Email, user.Email),       // الإيميل
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // رقم فريد للتوكن
                };

                        // 2. 🔥 إصلاح هام: إضافة الرولز للكليمز 🔥
                        var UserRoles = await _userManager.GetRolesAsync(user);
                        foreach (var role in UserRoles)
                        {
                            UserClaims.Add(new Claim(ClaimTypes.Role, role));
                        }

                        var SignKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
                        var token = new JwtSecurityToken(
                           issuer: _configuration["JWT:Issuer"],      // 👈 قراءة من الملف
                           audience: _configuration["JWT:Audience"],  // 👈 قراءة من الملف
                           expires: DateTime.Now.AddDays(30),
                            claims: UserClaims, // 👈 3. 🔥 دي أهم حاجة كانت ناقصة 🔥
                            signingCredentials: new SigningCredentials(SignKey, SecurityAlgorithms.HmacSha256)
                        );

                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(token),
                            expiration = token.ValidTo
                        });
                    }
                }
                return Unauthorized("Invalid Email or Password"); // يفضل ترجع Unauthorized بدل BadRequest في اللوجن
            }
            return BadRequest(ModelState);
        }

        [HttpPost("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { Message = "Logged out successfully." });
        }
    }
}
