using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Services.Interfaces.User;
using ECommerceApi.DTOs.UserDto;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(RegistrarUserDto dto)
        {
            var result = await _authService.RegistrarAsync(dto);

            if (result == null) return BadRequest("Email already Exists"); 

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null) return Unauthorized("Invalid Email or Password");

            return Ok(result);
        }
    }
}
