using BCryptNet;
using E_GameStore.Context;
using E_GameStore.Dtos;
using E_GameStore.Dtos.User;
using E_GameStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_GameStore.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DataContext _dBCotext;
        public UserController(DataContext dBCotext)
        {
            _dBCotext = dBCotext;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            try
            {
                var users = (from u in _dBCotext.Users
                             select new UserDto
                             {
                                 username = u.username,
                                 email = u.email
                             }).ToList();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetUserById/{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                var user = (from u in _dBCotext.Users
                            where u.Id == id
                            select new UserDto
                            {
                                username = u.username,
                                email = u.email
                            }).FirstOrDefault();

                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] RegisterDto userDto)
        {
            try
            {
                if (userDto == null)
                {
                    return BadRequest();
                }
                if (_dBCotext.Users.Any(u => u.email == userDto.email))
                    return BadRequest("Email already exists");
                var user = new User
                {
                    username = userDto.username,
                    email = userDto.email
                };
                user.hashedpassword = BCrypt.HashPassword(userDto.password);
                _dBCotext.Users.Add(user);
                _dBCotext.SaveChanges();
                var resultDto = new UserDto { username = user.username, email = user.email }; // Create a new UserDto object to return the created user's details without the password.
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, resultDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("DeleteUser/{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = _dBCotext.Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound();
                }
                _dBCotext.Users.Remove(user);
                _dBCotext.SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut("UpdateUser/{id}")]
        public IActionResult UpdateUser(int id, [FromBody] RegisterDto userDto)
        {
            try
            {
                var user = _dBCotext.Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound();
                }
                user.username = userDto.username;
                user.email = userDto.email;
                user.hashedpassword = BCrypt.HashPassword(userDto.password);
                _dBCotext.SaveChanges();
                return Ok(new UserDto { username = user.username, email = user.email });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
