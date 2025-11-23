using Infra.Models;

namespace Infra.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryEntity>> GetCategoriesByUserNameAsync(string userName);
        Task<CategoryEntity> GetCategoryByIdAsync(string userName, int id);
        Task<(bool IsSuccess, string Message)> AddCategoryAsync(string userName, CategoryEntity category);
        Task<(bool isSuccess, string Message)> RemoveCategoryAsync(string userName, int categoryId);
        Task<(bool IsSuccess, string Message)> UpdateCategoryAsync(string userName, CategoryEntity category);
    }
}