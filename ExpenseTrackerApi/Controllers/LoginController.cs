using Infra.Dtos;
using Infra.Extensions;
using Infra.Helpers;
using Infra.Models;
using Infra.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ExpenseTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        public LoginController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto user)
        {
            try
            {
                var registrationSuccess = await _userService.RegisterUserAsync(user);
                if (registrationSuccess is false)
                {
                    return BadRequest("Registration failed!");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
         
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto user)
        {
            try
            {
                var token = await _userService.LoginUserAsync(user);
                if (string.IsNullOrEmpty(token))
                {
                    return BadRequest("Login failed!");
                }
                return Ok(token);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
