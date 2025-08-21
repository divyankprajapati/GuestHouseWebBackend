using GuestHouseWebProject.DTOS;
using GuestHouseWebProject.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static GuestHouseWebProject.DTOS.UserDto;

namespace GuestHouseWebProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto.RegisterDto registerDto)
        {
            var result = await _userService.RegisterAsync(registerDto);
            if (result == "User already exists!")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _userService.LoginAsync(loginDto);

            if (result == null)
                return Unauthorized(new { message = "Invalid username or password" });

            return Ok(result); 
        }


    }
}
