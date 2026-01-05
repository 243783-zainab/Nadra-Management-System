using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NadraApi.DTOs;
using NadraApi.DTOs.NadraApi.DTOs;
using NadraApi.Helpers;
using System.IdentityModel.Tokens.Jwt;



namespace NadraApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _config;

        public AuthController(UserManager<IdentityUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user != null && await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                var roles = await _userManager.GetRolesAsync(user);
                var token = JwtHelper.GenerateToken(user, roles, _config);
                return Ok(new { token });
            }
            return Unauthorized();
        }
    }

}
