using neneticket_backend.DTO.Cinemas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace neneticket_backend.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CinemasController : ControllerBase
{
    private readonly ICinemaService _service;

    public CinemasController(ICinemaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { Message = "Không tìm thấy rạp!" });

        return Ok(data);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create([FromBody] CreateCinemaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateAsync(dto);

        return Ok(new
        {
            Message = "Tạo rạp thành công!",
            Data = result
        });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCinemaDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var success = await _service.UpdateAsync(id, dto);
        if (!success)
            return NotFound(new { Message = "Không tìm thấy rạp để cập nhật!" });

        return Ok(new { Message = "Cập nhật thành công!" });
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var success = await _service.DeactivateAsync(id);
        if (!success)
            return NotFound(new { Message = "Không tìm thấy rạp!" });

        return Ok(new { Message = "Rạp đã bị khóa!" });
    }
}