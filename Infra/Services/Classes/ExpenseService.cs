using Infra.Models;
using Infra.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infra.Services.Classes
{
    public class ExpenseService : IExpenseService
    {
        private string filePath;
        private List<ExpenseEntity> expenses;
        private readonly IUserService _userService;

        public ExpenseService(string fileName, IUserService userService)
        {
            filePath = Path.Combine(Environment.CurrentDirectory, fileName);
            if (File.Exists(filePath) is false)
            {
                var fs = File.Create(filePath);
                fs.Close();
            }
            _userService = userService;
        }
        
        public async Task<List<ExpenseEntity>> GetExpensesByCategoryIdAsync(string userName, int id)
        {
            var user =  await _userService.GetUserByNameAsync(userName);
            if (user is null)
            {
                throw new Exception("User not found.");
            }

            var category = user.Categories.FirstOrDefault(x => x.Id == id);
            if(category is null)
            {
                throw new Exception("Category not found.");
            }

            return category.Expenses;
        }

        public async Task<(bool IsSuccess, string Message)> AddExpenseAsync(string userName, int categoryId, ExpenseEntity expense)
        {
            var users = await _userService.GetUsersAsync();
            if(users is null || users.Count == 0)
            {
                return (false, "No users found.");
            }   

            var user = users.FirstOrDefault( x => x.UserName == userName);
            if (user is null)
            {
                return (false, "User not found.");
            }
       

            var category = user.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category is null)
            {
                return (false, "Category not found.");
            }

            if (category.Expenses is null)
            {
                category.Expenses = new List<ExpenseEntity>();
            }

            expense.Id = category.Expenses.Last().Id + 1;
            category.Expenses.Add(expense);
            var deserialzer = JsonConvert.SerializeObject(users);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Expense added successfully.");
        }

        public async Task<(bool IsSuccess, string Message)> RemoveExpenseAsync(string userName, int categoryId, int expenseId)
        {
            var users = await _userService.GetUsersAsync();
            if (users is null || users.Count == 0)
            {
                return (false, "No users found.");
            }
            var user = users.FirstOrDefault(x => x.UserName == userName);
            if (user is null)
            {
                return (false, "User not found.");
            }
            var category = user.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category is null)
            {
                return (false, "Category not found.");
            }
            var expense = category.Expenses.FirstOrDefault(x => x.Id == expenseId);
            if (expense is null)
            {
                return (false, "Expense not found.");
            }
            category.Expenses.Remove(expense);
            var deserialzer = JsonConvert.SerializeObject(users);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Expense removed successfully.");
        }
        public async Task<ExpenseEntity> GetExpenseByIdAsync(string userName, int categoryId, int expenseId)
        {
            var user = await _userService.GetUserByNameAsync(userName);
            if (user is null)
            {
                throw new Exception("User not found.");
            }
            var category = user.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category is null)
            {
                throw new Exception("Category not found.");
            }
            var expense = category.Expenses.FirstOrDefault(x => x.Id == expenseId);
            if (expense is null)
            {
                throw new Exception("Expense not found.");
            }
            return expense;
        }
        public async Task<(bool IsSuccess, string Message)> UpdateExpenseAsync(string userName, int categoryId, ExpenseEntity expense)
        {
            var users = await _userService.GetUsersAsync();
            if (users is null || users.Count == 0)
            {
                return (false, "No users found.");
            }
            var user = users.FirstOrDefault(x => x.UserName == userName);
            if (user is null)
            {
                return (false, "User not found.");
            }
            var category = user.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category is null)
            {
                return (false, "Category not found.");
            }
            var existingExpense = category.Expenses.FirstOrDefault(x => x.Id == expense.Id);
            if (existingExpense is null)
            {
                return (false, "Expense not found.");
            }
            existingExpense.Amount = expense.Amount;
            existingExpense.Date = expense.Date;
            existingExpense.Description = expense.Description;
            var deserialzer = JsonConvert.SerializeObject(users);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Expense updated successfully.");
        }
    }
}
