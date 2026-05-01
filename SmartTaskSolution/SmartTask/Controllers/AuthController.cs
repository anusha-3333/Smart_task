using Microsoft.AspNetCore.Mvc;
using SmartTask.Application.Services;
using SmartTask.Domain.Entities;

namespace SmartTask.Controllers   
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string username, string password)
        {
            var res = await _auth.Register(username, password);
            return Ok(res);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var token = await _auth.Login(username, password);
            if (token == null) return Unauthorized();

            return Ok(token);
        }
    }
}