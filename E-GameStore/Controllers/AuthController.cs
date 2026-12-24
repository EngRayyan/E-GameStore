using BCryptNet;
using E_GameStore.Context;
using E_GameStore.Dtos;
using E_GameStore.Dtos.Auth;
using E_GameStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
        [HttpPost]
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
            if(!BCrypt.Verify(loginDto.password, user.hashedpassword))
            {
                return Unauthorized(new Exception("Invalid password"));
            }
            var token = GenerateJwtToken(user);
            return Ok(token);
        }
        private TokenDto GenerateJwtToken(User user)
        {
            string role;
            var claims = new List<System.Security.Claims.Claim>();
            claims.Add(new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new System.Security.Claims.Claim(ClaimTypes.Name, user.username));
            




        }
    }
}
