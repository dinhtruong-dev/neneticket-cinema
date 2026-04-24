using neneticket_backend.DTO.Movies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        public MoviesController(IMovieService movieService) => _movieService = movieService;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? search)
        {
            var movies = await _movieService.GetMoviesAsync(search);
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movie = await _movieService.GetMovieDetailAsync(id);
            if (movie == null) return NotFound(new { Message = $"Không tìm thấy phim có ID {id}" });
            return Ok(movie);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create([FromBody] CreateMovieDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _movieService.CreateMovieAsync(dto);
                return Ok(new { Message = "Thêm phim thành công!", Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMovieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _movieService.UpdateMovieAsync(id, dto);

            if (!success)
                return NotFound(new { Message = "Không tìm thấy phim!" });

            return Ok(new { Message = "Cập nhật phim thành công!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _movieService.RemoveMovieAsync(id);
            if (!success) return NotFound(new { Message = "Xóa thất bại, không tìm thấy phim" });

            return Ok(new { Message = "Đã xóa phim thành công!" });
        }

        [HttpGet("hot")]
        public async Task<IActionResult> GetHot()
        {
            var result = await _movieService.GetHotMoviesAsync();
            return Ok(result);
        }
    }
}