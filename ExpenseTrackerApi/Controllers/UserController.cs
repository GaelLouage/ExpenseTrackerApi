using Infra.Enums;
using Infra.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;

namespace ExpenseTrackerApi.Controllers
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

        [HttpGet("getUserInfo")]
        [Authorize(Roles = $"{Roles.SuperAdmin},{Roles.Admin}")]

        public async Task<IActionResult> GetUsersAsync()
        {
            var loggedInUser = HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var users = await _userService.GetUsersAsync();
            if(users is null || users.Count == 0)
            {
                return NotFound("No users found.");
            }
            return Ok(users);
        }

        [HttpGet("getLoggedInUser/{userName}")]
        public async Task<IActionResult> GetLoggedInUserAsync(string userName)
        {
            var loggedInUser = HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(loggedInUser))
            {
                return BadRequest("User not found in token.");
            }

            if(userName != loggedInUser)
            {
                return BadRequest("Bad username!");
            }

            var user = await _userService.GetLoggedInUserAsync(userName);
            if (user is null) 
            {
                return BadRequest(user);
            }

            return Ok(user);
        }
    }
}
