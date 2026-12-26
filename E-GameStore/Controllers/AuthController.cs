using BCryptNet;
using E_GameStore.Context;
using E_GameStore.Dtos;
using E_GameStore.Dtos.Auth;
using E_GameStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_GameStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DataContext _dBCotext;
        public AuthController(DataContext dBCotext)
        {
            _dBCotext = dBCotext;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null)
            {
                return BadRequest();
            }
            var user = _dBCotext.Users.FirstOrDefault(u => u.email == loginDto.email || u.username ==loginDto.username);
            if (user == null)
            {
                return Unauthorized(new Exception("User not found"));
            }
            if (!BCrypt.Verify(loginDto.password, user.hashedPassword))
            {
                return Unauthorized(new Exception("Invalid password"));
            }
            var token = GenerateJwtToken(user);
            return Ok(token);
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto registerDto)
        {
            if (registerDto == null)
            {
                return BadRequest();
            }
            var existingUser = _dBCotext.Users.FirstOrDefault(u => u.username == registerDto.username || u.email == registerDto.email);
            if (existingUser != null)
            {
                return BadRequest(new Exception("Username or email already exists"));
            }
            var hashedPassword = BCrypt.HashPassword(registerDto.password);
            var user = new User
            {
                username = registerDto.username,
                email = registerDto.email,
                hashedPassword = hashedPassword,
                isAdmin = false
            };
            _dBCotext.Users.Add(user);
            _dBCotext.SaveChanges();
            return Ok(new { message = "User registered successfully" });
        }
        private TokenDto GenerateJwtToken(User user)
        {
            string role;
            var claims = new List<System.Security.Claims.Claim>();
            claims.Add(new(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new (ClaimTypes.Name, user.username));
            if (user.isAdmin)
            {
                role = "Admin";
            }
            else
            {
                role = "User";
            }
            claims.Add(new (ClaimTypes.Role, role));
            var key= new SymmetricSecurityKey(Encoding.UTF8.GetBytes("k9#P2$vL8@mQ5!xR7*wZ4&cN1^bT6+yF"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenSettings=new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
                );
            var token = new JwtSecurityTokenHandler().WriteToken(tokenSettings);
            return new TokenDto { Token = token, Role = role };
        }
    }
}
