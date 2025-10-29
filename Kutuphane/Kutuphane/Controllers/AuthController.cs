
using Kutuphane.Models;
using Kutuphane.Service;
using Microsoft.AspNetCore.Mvc;

namespace Kutuphane.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            if (string.IsNullOrWhiteSpace(newUser.Username) || string.IsNullOrWhiteSpace(newUser.PasswordHash))
                return BadRequest("Username ve Password zorunlu.");

            _userService.AddUser(newUser);
            return Ok(new { message = "Kullanıcı başarıyla eklendi 🦋" });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginUser)
        {
            var user = _userService.Authenticate(loginUser.Username, loginUser.PasswordHash);
            if (user == null)
                return Unauthorized(new { message = "Kullanıcı adı veya şifre yanlış." });

            return Ok(new
            {
                Username = user.Username,
                Token = user.PasswordHash // Token burada geçici olarak PasswordHash içinde
            });
        }
    }
}
