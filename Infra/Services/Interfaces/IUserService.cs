using Infra.Dtos;
using Infra.Models;

namespace Infra.Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> RegisterUserAsync(UserDto user);
        Task<string> LoginUserAsync(LoginDto user);
        Task<List<UserEntity>> GetUsersAsync();
        Task<UserEntity> GetUserByNameAsync(string userName);
        Task<UserDto> GetLoggedInUserAsync(string userName);
    }
}