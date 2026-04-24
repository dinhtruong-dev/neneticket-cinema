using neneticket_backend.DTO.CinemasBrand;
using neneticket_backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CinemaBranchesController : ControllerBase
    {
        private readonly ICinemaBranchService _service;


        public CinemaBranchesController(ICinemaBranchService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null)
                return NotFound(new { Message = "Không tìm thấy chi nhánh!" });

            return Ok(data);
        }

        [HttpGet("cinema/{cinemaId}")]
        public async Task<IActionResult> GetByCinema(int cinemaId)
        {
            return Ok(await _service.GetByCinemaIdAsync(cinemaId));
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create(CreateCinemaBranchDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(new { Message = "Tạo chi nhánh thành công!", Data = result });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, UpdateCinemaBranchDto dto)
        {
            var success = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound();

            return Ok(new { Message = "Cập nhật thành công!" });
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var success = await _service.DeactivateAsync(id);
            if (!success) return NotFound();

            return Ok(new { Message = "Đã khóa chi nhánh!" });
        }

        [HttpPatch("{id}/activate")]
        public async Task<IActionResult> Activate(int id)
        {
            var success = await _service.ActivateAsync(id);
            if (!success) return NotFound();

            return Ok(new { Message = "Đã mở chi nhánh!" });
        }
    }
}
