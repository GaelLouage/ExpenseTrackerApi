using Infra.Models;

namespace Infra.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<ExpenseEntity?> GetExpenseByIdAsync(string userName, int categoryId, int expenseId);
        Task<List<ExpenseEntity>> GetExpensesByCategoryIdAsync(string userName, int id);
        Task<(bool IsSuccess, string Message)> AddExpenseAsync(string userName, int categoryId, ExpenseEntity expense);
        Task<(bool IsSuccess, string Message)> RemoveExpenseAsync(string userName, int categoryId, int expenseId);
        Task<(bool IsSuccess, string Message)> UpdateExpenseAsync(string userName, int categoryId, ExpenseEntity expense);

    }
}