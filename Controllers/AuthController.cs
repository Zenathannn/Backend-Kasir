using Backend_Kasir.Database;
using Backend_Kasir.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Backend_Kasir.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(KasirContext _context, IConfiguration _config) : ControllerBase
    {
        KasirContext _context = _context;


        private string GenerateJwtToken(string email, string password, string role)
        {
            var clamins = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: clamins, expires: DateTime.Now.AddDays(1), signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginModel request)
        {
            var user = _context.Users.Include(f => f.Role).FirstOrDefault(f => f.Email == request.Email && f.Password == request.Password);
            if (user != null)
            {
                var role = user.Role?.NamaRole switch
                {
                    "Admin" => "Admin",
                    _ => "Petugas"
                };
                return Ok(GenerateJwtToken(request.Email, request.Password, role));
            }
            return NotFound(new { message = "login gagal" });
        }

        [HttpPost("Register")]
        public IActionResult Register(RegisterModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.NamaLengkap) || string.IsNullOrWhiteSpace(request.NoHp))
            {
                return BadRequest(new { message = "Data is not null or empty" });
            }
            User user = new User()
            {
                Username = request.Username,
                Password = request.Password,
                Email = request.Email,
                NamaLengkap = request.NamaLengkap,
                NoHp = request.NoHp,
                RoleId = 2
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            var namaRole = _context.Roles.FirstOrDefault(f => f.RoleId == user.RoleId)?.NamaRole;
            if (namaRole == null) return NotFound(new { message = "Nama role tidak ada" });
            return Ok(GenerateJwtToken(user.Email, user.Password, namaRole));
        }

        [HttpGet("Me"), Authorize(Roles = "Admin,Petugas")]
        public IActionResult GetMe()
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized(new { message = "Email not found in token" });
            }
            var user = _context.Users.Include(u => u.Role).FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }
            return Ok(new
            {
                Id = user.UserId,
                Username = user.Username,
                Name = user.NamaLengkap,
                Email = user.Email,
                NoHp = user.NoHp,
                Role = user.Role?.NamaRole
            });
        }
    }
}
