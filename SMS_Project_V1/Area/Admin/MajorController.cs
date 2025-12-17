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
    [Authorize(Roles = Helper.Admin)]
    public class MajorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public MajorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> AllMajors()
        {
            var majors = await _unitOfWork.Major.GetAll();
            return Ok(majors);
        }

        [HttpPost("AddMajor")]
        public async Task<IActionResult> AddMajor(MajorDTO majorDTO)
        {
            majorDTO.NewMajoer.Id = Guid.NewGuid();
            if (ModelState.IsValid)
            {
                var major = new Major
                {
                    Id = majorDTO.NewMajoer.Id,
                    Name = majorDTO.NewMajoer.Name,
                    Code = majorDTO.NewMajoer.Code,
                    DepartmentId = majorDTO.NewMajoer.DepartmentId,
                    Credits_Required = majorDTO.NewMajoer.Credits_Required
                };
                await _unitOfWork.Major.AddAsync(major);
               await _unitOfWork.CompleteAsync();
                return Ok();
            }
            return BadRequest(ModelState);
        }
        [HttpGet("GetMajorById/{Id:guid}")]
        public async Task<IActionResult> GetMajorById(Guid Id)
        {
            var major = await _unitOfWork.Major.GetBy(x => x.Id == Id , wordInclude: "Department");
            if (major != null)
            {
                var majorDTO = new MajorDTO
                {
                    NewMajoer = new NewMajoer
                    {
                        Id = major.Id,
                        Name = major.Name,
                        Code = major.Code,
                        DepartmentId = major.DepartmentId,
                        DepartmentName = major.Department?.Name,
                        Credits_Required = major.Credits_Required
                    },
                    Departments = await _unitOfWork.Department.GetAll()
                };
                return Ok(majorDTO);
            }
            return NotFound();
        }
        [HttpPut("EditMajor/{Id:guid}")]
        public async Task<IActionResult> EditMajor([FromBody] MajorDTO majorDTO,Guid Id)
        {
            var major= await _unitOfWork.Major.GetBy(x => x.Id == Id);
            if (ModelState.IsValid)
            {
                if (major != null)
                {
                    major.Name = majorDTO.NewMajoer.Name;
                    major.Code = majorDTO.NewMajoer.Code;
                    major.DepartmentId = majorDTO.NewMajoer.DepartmentId;
                    major.Credits_Required = majorDTO.NewMajoer.Credits_Required;
                    _unitOfWork.Major.Update(major);
                    await _unitOfWork.CompleteAsync();
                    return Ok();
                }
                return NotFound();
            }
            return BadRequest(ModelState);
        }
        [HttpGet("SearchMajor/{name}")]
        public async Task<IActionResult> SearchMajor(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Ok();
            }
            var Major= await _unitOfWork.Major.GetAll(x=>x.Code.Contains(name) || x.Name.Contains(name));
            if(Major != null)
            {
                return Ok(Major);
            }
            return NotFound();
        }
    }
}
