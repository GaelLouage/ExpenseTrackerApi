using Infra.Models;
using Infra.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace ExpenseTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService expenseService;
        private readonly IUserService userService;
        public ExpensesController(IExpenseService expenseService, IUserService userService)
        {
            this.expenseService = expenseService;
            this.userService = userService;
        }


        [HttpGet("getExpenseByCategoryId/{id}")]
        public async Task<IActionResult> GetExpenseByCategoryIdAsync(int id)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            
            var expenses = await expenseService.GetExpensesByCategoryIdAsync(logedInUser, id);
            if(expenses is null)
            {
                return NotFound("Expense not found");
            }
            return Ok(expenses);
        }

        [HttpGet("getExpenseById/{categoryId}/{expenseId}")]
        public async Task<IActionResult> GetExpenseByIdAsync(int categoryId, int expenseId)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var expense = await expenseService.GetExpenseByIdAsync(logedInUser, categoryId, expenseId);
            if (expense is null)
            {
                return NotFound("Expense not found");
            }
            return Ok(expense);
        }   

        [HttpPost("getExpenseByCategoryIdttt/{id}/addExpense")]
        public async Task<IActionResult> AddExpenseAsync(int id, ExpenseEntity expense)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var (IsSuccess, Message) = await expenseService.AddExpenseAsync(logedInUser, id, expense);
            if (IsSuccess is false)
            {
                return BadRequest(Message);
            }
            return Ok(Message);
        }

        [HttpPost("getExpenseByCategoryIdttt/{id}/removeExpense")]
        public async Task<IActionResult> RemoveExpenseAsync(int id, int expenseId)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }
            var (IsSuccess, Message) = await expenseService.RemoveExpenseAsync(logedInUser, id, expenseId);
            if (IsSuccess is false)
            {
                return BadRequest(Message);
            }
            return Ok(Message);
        }

        [HttpPut("updateExpense/{categoryId}/{expenseId}")]
        public async Task<IActionResult> UpdateExpenseAsync(int categoryId, int expenseId, ExpenseEntity updatedExpense)
        {
            var logedInUser = HttpContext?.User?.FindFirst(ClaimTypes.UserData)?.Value;
            if (string.IsNullOrEmpty(logedInUser))
            {
                return BadRequest("User not found in token.");
            }

            (bool IsSuccess, string Message) = await expenseService.UpdateExpenseAsync(logedInUser, categoryId, updatedExpense);
            if (!IsSuccess)
            {
                return BadRequest(Message);
            }
            return Ok("Expense updated successfully.");
        }
    }
}
