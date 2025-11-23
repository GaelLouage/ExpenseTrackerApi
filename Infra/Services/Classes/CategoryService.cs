using Infra.Models;
using Infra.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Services.Classes
{
    public class CategoryService : ICategoryService
    {
        private string filePath;
        public CategoryService(string fileName)
        {
            filePath = Path.Combine(Environment.CurrentDirectory, fileName);
            if (File.Exists(filePath) is false)
            {
                var fs = File.Create(filePath);
                fs.Close();
            }
        }
        public async Task<List<CategoryEntity>> GetCategoriesByUserNameAsync(string userName)
        {
            UserEntity? user = await GetUserCategories(userName);

            if (user is null)
            {
                throw new ArgumentException("User not found.");
            }
            return user.Categories;
        }



        public async Task<CategoryEntity> GetCategoryByIdAsync(string userName, int id)
        {
            UserEntity? user = await GetUserCategories(userName);

            if (user is null)
            {
                throw new ArgumentException("User not found.");
            }

            var category = user.Categories.FirstOrDefault(x => x.Id == id);
            if (category is null)
            {
                throw new ArgumentException("Category not found.");
            }

            return category;
        }
        public async Task<(bool isSuccess, string Message)> RemoveCategoryAsync(string userName, int categoryId)
        {
            UserEntity? user = await GetUserCategories(userName);
            if (user is null)
            {
                return (false, "User not found.");
            }
            var category = user.Categories.FirstOrDefault(x => x.Id == categoryId);
            if (category is null)
            {
                return (false, "Category not found.");
            }
            user.Categories.Remove(category);
            //get all cateogries and update
            var read = await File.ReadAllTextAsync(filePath);
            var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserEntity>>(read);
            data.FirstOrDefault(x => x.UserName == userName).Categories = user.Categories;
            var deserialzer = JsonConvert.SerializeObject(data);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Category removed successfully.");
        }
        public async Task<(bool IsSuccess, string Message)> AddCategoryAsync(string userName, CategoryEntity category)
        {
            UserEntity? user = await GetUserCategories(userName);
            if (user is null)
            {
                return (false, "User not found.");
            }

            if (user.Categories.Any(x => x.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Category with the same name already exists.");
            }

            category.Id = user.Categories.Count > 0 ? user.Categories.Max(x => x.Id) + 1 : 1;

            user.Categories.Add(category);
            //get all cateogries and update
            var read = await File.ReadAllTextAsync(filePath);
            var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserEntity>>(read);
            data.FirstOrDefault(x => x.UserName == userName).Categories = user.Categories;

            var deserialzer = JsonConvert.SerializeObject(data);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Category added successfully.");
        }

        public async Task<(bool IsSuccess, string Message)> UpdateCategoryAsync(string userName, CategoryEntity category)
        {
            UserEntity? user = await GetUserCategories(userName);
            if (user is null)
            {
                return (false, "User not found.");
            }
            var existingCategory = user.Categories.FirstOrDefault(x => x.Id == category.Id);
            if (existingCategory is null)
            {
                return (false, "Category not found.");
            }
            if (user.Categories.Any(x => x.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase) && x.Id != category.Id))
            {
                return (false, "Another category with the same name already exists.");
            }
            existingCategory.Name = category.Name;
            //get all cateogries and update
            var read = await File.ReadAllTextAsync(filePath);
            var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserEntity>>(read);
            data.FirstOrDefault(x => x.UserName == userName).Categories = user.Categories;
            var deserialzer = JsonConvert.SerializeObject(data);
            await File.WriteAllTextAsync(filePath, deserialzer);
            return (true, "Category updated successfully.");
        }
        private async Task<UserEntity?> GetUserCategories(string userName)
        {
            var read = await File.ReadAllTextAsync(filePath);
            var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserEntity>>(read);
            var user = data.FirstOrDefault(x => x.UserName == userName);
            return user;
        }
    }
}
