using Infra.Dtos;
using Infra.Enums;
using Infra.Extensions;
using Infra.Helpers;
using Infra.Models;
using Infra.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens.Experimental;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Services.Classes
{
    public class UserService : IUserService
    {
        private string _filePath;
        private List<UserEntity> _users;
        private readonly IConfiguration _config;

        public UserService(IConfiguration config, string filePath)
        {
            _config = config;
            _filePath = Path.Combine(Environment.CurrentDirectory, filePath);
        }
        public async Task<List<UserEntity>> GetUsersAsync()
        {
            var users = await GetAllUsersAsync();
            return users ?? new List<UserEntity>();
        }
        public async Task<UserDto> GetLoggedInUserAsync(string userName)
        {
            var user = (await GetAllUsersAsync())
                .FirstOrDefault(x => x.UserName == userName);
            if (user is null) 
            {
                return new UserDto();
            }
            return new UserDto()
            {
                UserName = userName,
                Role = user.Role,
            };
        }
        public async Task<UserEntity> GetUserByNameAsync(string userName)
        {
            var users = await GetAllUsersAsync();
            var user = users.FirstOrDefault(x => x.UserName == userName);
            if(user is null)
            {
                throw new ArgumentException("User not found.");
            }
            return user;
        }
        public async Task<bool> RegisterUserAsync(UserDto userDto)
        {
            RegistrationValidation(userDto);

            var hashedPassword = userDto.Password.HashPassword();   
            _users = await GetAllUsersAsync() ?? new List<UserEntity>();
            if (_users.Any(x => x.UserName == userDto.UserName))
            {
                throw new ArgumentException("Username not available.");
            }
            var id = 1;

            if (_users is not null && _users.Count >= 1) 
            {
                id = _users.Max(x => x.Id) + 1;
            }

            var user = new UserEntity
            {
                Id = id,
                UserName = userDto.UserName,
                Password = hashedPassword,
                Role = Roles.User
            };
          
         
            if (!System.IO.File.Exists(_filePath))
            {
                var fs = File.Create(_filePath);
                fs.Close();
            }

            _users.Add(user);
            var convert = JsonConvert.SerializeObject(_users);
            await System.IO.File.WriteAllTextAsync(_filePath, convert);
            return true;
        }

        public async Task<string> LoginUserAsync(LoginDto user)
        {
            var users =  await GetAllUsersAsync();
  
            var userToFind = users.FirstOrDefault(x => x.UserName.Equals(user.UserName));
            if (userToFind is null)
            {
                throw new ArgumentException("Invalid username or password!");
            }
            var isValidPassword = user.Password.VerifyPassword(userToFind.Password);
            LoginValidation(userToFind, user, isValidPassword);
           var token =  AuthHelpers.GenerateJWTToken(_config, userToFind);
            return token;
        }

        private  async Task<List<UserEntity>> GetAllUsersAsync()
        {
            if (!System.IO.File.Exists(_filePath))
            {
                return null;
            }
            var read = await System.IO.File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrEmpty(read))
            {
                return null;
            }
            var data = JsonConvert.DeserializeObject<List<UserEntity>>(read);
            if (data is null)
            {
                return null;
            }

            return data;
        }

        private static void LoginValidation(UserEntity user,LoginDto userDto, bool isValidPassword)
        {
            if (string.IsNullOrEmpty(user.UserName))
            {
                throw new ArgumentException("Username required!", nameof(user.UserName));
            }
            if (string.IsNullOrEmpty(user.Password))
            {
                throw new ArgumentException("Password required!", nameof(user.Password));
            }
            if (isValidPassword is false)
            {
                throw new ArgumentException("Invalid username or password!");
            }
            if(user.UserName != userDto.UserName)
            {
                throw new ArgumentException("Invalid username or password!");
            }
        }

        private static void RegistrationValidation(UserDto user)
        {
            if (string.IsNullOrEmpty(user.UserName))
            {
                throw new ArgumentException("Username required!", nameof(user.UserName));
            }
            if (string.IsNullOrEmpty(user.Password))
            {
                throw new ArgumentException("Password required!", nameof(user.Password));
            }
        }
    }
}
