using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update.Internal;
using myProject.Domain.Model;
using myProject.Infurastructure.DTO;
using myProject.Infurastructure.Repository;

namespace SMS_Project_V1.Area.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public DepartmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> AllDepartments()
        {
            var departments = await _unitOfWork.Department.GetAll();
            return Ok(departments);
        }
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment(Department department)
        {
            if(ModelState.IsValid)
            {
                department.Id  = Guid.NewGuid();
                await  _unitOfWork.Department.AddAsync(department);
                await _unitOfWork.CompleteAsync();
                return Ok();
            }
            return BadRequest(ModelState);
        }
        [HttpGet("GetDeprtmentByIdForEdit/{Id:guid}")]
        public async Task<IActionResult> GetDeprtmentByIdForEdit(Guid Id)
        {
            var dept = await _unitOfWork.Department.GetBy(x => x.Id == Id);
            if (dept != null)
            {
                var DeptDTO = new Department
                {
                    Id = dept.Id,
                    Name = dept.Name,
                    Code = dept.Code
                };
                return Ok(DeptDTO);
            }
            return NotFound();
        }
        [HttpPut("EditDepartment/{Id:guid}")]
        public async Task<IActionResult> EditDepartment([FromBody]DepartmentDTO NewDept,Guid Id)
        {
            var Olddept = await _unitOfWork.Department.GetBy(x=>x.Id == Id);
            if (ModelState.IsValid)
            {
                if (Olddept != null)
                {
                    Olddept.Id = NewDept.Id;
                    Olddept.Name = NewDept.Name;
                    Olddept.Code = NewDept.Code;
                    _unitOfWork.Department.Update(Olddept);
                    await _unitOfWork.CompleteAsync();
                    return Ok("Done Update");
                }
                return NotFound();
            }
            return NotFound(ModelState);
        }
        [HttpDelete("DeleteDepartment/{Id:guid}")]
        public async Task<IActionResult> DeleteDepartment(Guid Id)
        {
            var dept = await _unitOfWork.Department.GetBy(x => x.Id == Id);
            if (dept != null)
            {
                _unitOfWork.Department.DeleteAlways(dept);
                await _unitOfWork.CompleteAsync();
                return Ok("Done Delete");
            }
            return NotFound();
        }
        [HttpGet("SearchDepartment/{name}")]
        public async Task<IActionResult> SearchDepartment(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Ok();
            }
            var search = await _unitOfWork.Department.GetAll(x => x.Name.Contains(name));
            if (search != null)
            {
                return Ok(search);
            }
            return NotFound();
        }
    }
}
