using Infra.Models;
using Infra.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("getCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var categories = await _categoryService.GetCategoriesByUserNameAsync(logedInUser);
             return Ok(categories);
         }

        [HttpGet("getCategory/{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var category = await _categoryService.GetCategoryByIdAsync(logedInUser, id);
            return Ok(category);
        }
        

        [HttpPost("addCategory/{userName}")]
        public async Task<IActionResult> AddCategory(CategoryEntity category)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var (IsSuccess, Message) = await _categoryService.AddCategoryAsync(logedInUser, category);
            if (IsSuccess is false)
            {
                return BadRequest(Message);
            }
            return Ok(Message);
        }

        [HttpPost("removeCategory/{categoryId}")]
        public async Task<IActionResult> RemoveCategory(int categoryId)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
          
            var (IsSuccess, Message) = await _categoryService.RemoveCategoryAsync(logedInUser, categoryId);
            if (IsSuccess is false)
            {
                return BadRequest(Message);
            }
            return Ok(Message);
        }

        [HttpPut("updateCategory/")]
        public async Task<IActionResult> UpdateCategory(CategoryEntity category)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }

            var (IsSuccess, Message) = await _categoryService.UpdateCategoryAsync(logedInUser,category);
            if (IsSuccess is false)
            {
                return BadRequest(Message);
            }
            return Ok(Message);
        }
    }
}
