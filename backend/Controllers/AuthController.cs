using neneticket_backend.Data;
using neneticket_backend.DTO.Auth;
using neneticket_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace neneticket_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _context.Accounts.AnyAsync(u => u.UserName == request.UserName))
                return BadRequest(new { message = "Tên tài khoản đã tồn tại." });

            var defaultRoleInfo = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == "Customer" || r.Id == "customer");

            if (defaultRoleInfo == null)
                return BadRequest(new { message = "Lỗi hệ thống: Quyền 'Customer' chưa được khởi tạo trong DB." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 3. Tạo tài khoản mới
                var newUser = new Account
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = request.UserName,
                    Email = request.Email,
                    PasswordHash = request.Password,
                    FullName = request.FullName,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _context.Accounts.Add(newUser);

                var accRole = new AccountRole
                {
                    AccountId = newUser.Id,
                    RoleId = defaultRoleInfo.Id 
                };
                _context.AccountRoles.Add(accRole);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Đăng ký thành công!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi khi lưu dữ liệu: " + ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Accounts
                .Include(a => a.AccountRoles)
                .ThenInclude(ar => ar.Role)
                .FirstOrDefaultAsync(u => u.UserName == request.UserName && u.PasswordHash == request.Password);

            if (user == null)
                return Unauthorized(new { message = "Tài khoản hoặc mật khẩu không chính xác." });

            if (!user.IsActive)
                return BadRequest(new { message = "Tài khoản của bạn đang bị khóa." });

            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim("FullName", user.FullName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var accRole in user.AccountRoles)
            {
                if (accRole.Role != null)
                {
                    claims.Add(new Claim(ClaimTypes.Role, accRole.Role.Name));
                }
            }

            // Tạo Token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                user = new
                {
                    user.Id,
                    user.UserName,
                    user.FullName,
                    roles = user.AccountRoles.Select(r => r.Role.Name)
                }
            });
        }
    }
}