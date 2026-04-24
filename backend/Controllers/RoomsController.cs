using neneticket_backend.DTO.Rooms;
using neneticket_backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetRoomDetailAsync(id);

            if (room == null)
                return NotFound(new { Message = "Không tìm thấy phòng này!" });

            return Ok(room);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Rows <= 0 || dto.Cols <= 0)
                return BadRequest(new { Message = "Số hàng và số cột phải lớn hơn 0!" });

            try
            {
                var result = await _roomService.CreateRoomWithSeatsAsync(dto);

                return Ok(new
                {
                    Message = $"Tạo phòng {result.Name} thành công với {dto.Rows * dto.Cols} ghế!",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Lỗi hệ thống!",
                    Detail = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _roomService.UpdateRoomAsync(id, dto);

            if (!success)
                return NotFound(new { Message = "Không tìm thấy phòng để cập nhật!" });

            return Ok(new { Message = "Cập nhật phòng thành công!" });
        }

        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var success = await _roomService.DeleteRoomAsync(id);

            if (!success)
                return NotFound(new { Message = "Không tìm thấy phòng." });

            return Ok(new { Message = "Phòng đã bị khóa!" });
        }

        [HttpPatch("{id}/activate")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Activate(int id)
        {
            var success = await _roomService.ActivateRoomAsync(id);

            if (!success)
                return NotFound(new { Message = "Không tìm thấy phòng." });

            return Ok(new { Message = "Phòng đã được mở khóa!" });
        }
    }
}