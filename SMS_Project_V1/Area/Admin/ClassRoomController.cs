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
    public class ClassRoomController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public ClassRoomController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [HttpGet("AllClassRooms")]
        public async Task<IActionResult> AllClassRooms()
        {
            var classRooms = await _unitOfWork.Class_Room.GetAll();
            return Ok(classRooms);
        }
        [HttpPost("AddClassRoom")]
        public async Task<IActionResult> AddClassRoom(ClassRoomDTO classRoomDto)
        {
            classRoomDto.Id = Guid.NewGuid();
            if (ModelState.IsValid)
            {
                var classRoom = new Class_Room
                {
                    Id = classRoomDto.Id,
                    Name = classRoomDto.Name,
                    Capacity = classRoomDto.Capacity,
                    Floor = classRoomDto.Floor,
                    Building = classRoomDto.Building,
                    Type = classRoomDto.Type,
                    IsAvailable = classRoomDto.IsAvailable
                };
                await _unitOfWork.Class_Room.AddAsync(classRoom);
                await _unitOfWork.CompleteAsync();
                return Ok();
            }
            return BadRequest(ModelState);
        }
        [HttpGet("GetClassRoomByIdForEdit/{Id:guid}")]
        public async Task<IActionResult> GetClassRoomByIdForEdit(Guid Id)
        {
            var classRoom = await _unitOfWork.Class_Room.GetBy(x => x.Id == Id);
            if (classRoom != null)
            {
                ClassRoomDTO classRoomDTO = new ClassRoomDTO
                {
                    Id = classRoom.Id,
                    Name = classRoom.Name,
                    Capacity = classRoom.Capacity,
                    Floor = classRoom.Floor,
                    Building = classRoom.Building,
                    Type = classRoom.Type,
                    IsAvailable = classRoom.IsAvailable
                };
                return Ok(classRoomDTO);
            }
            return NotFound();
        }
        [HttpPut("EditClassRoom/{Id:guid}")]
        public async Task<IActionResult> EditClassRoom([FromBody] ClassRoomDTO NewClassRoom, Guid Id)
        {
            var OldClassRoom = await _unitOfWork.Class_Room.GetBy(x => x.Id == Id);
            if (ModelState.IsValid)
            {
                if (OldClassRoom != null)
                {
                    OldClassRoom.Name = NewClassRoom.Name;
                    OldClassRoom.Capacity = NewClassRoom.Capacity;
                    OldClassRoom.Floor = NewClassRoom.Floor;
                    OldClassRoom.Building = NewClassRoom.Building;
                    OldClassRoom.Type = NewClassRoom.Type;
                    OldClassRoom.IsAvailable = NewClassRoom.IsAvailable;
                    _unitOfWork.Class_Room.Update(OldClassRoom);
                    await _unitOfWork.CompleteAsync();
                    return Ok("Done Update");
                }
                return NotFound();
            }
            return BadRequest(ModelState);
        }
        [HttpDelete("DeleteClassRoom/{Id:guid}")]
        public async Task<IActionResult> DeleteClassRoom(Guid Id)
        {
            var classRoom = await _unitOfWork.Class_Room.GetBy(x => x.Id == Id);

            if(classRoom != null)
            {
                _unitOfWork.Class_Room.DeleteAlways(classRoom);
                await _unitOfWork.CompleteAsync();
                return Ok("Done Delete");
            }
            return NotFound();
        }
        [HttpGet("SearchClassRoom/{name}")]
        public async Task<IActionResult> SearchClassRoom(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return Ok();
            }
            var search=await _unitOfWork.Class_Room.GetAll(x=>x.Name.Contains(name));
            if(search!=null)
            {
                return Ok(search);
            }
            return NotFound();
        }
    }
}
