using Acd_Case_Business.Dtos.UserDtos;
using Acd_Case_Business.Interfaces;
using Acd_Case_Data.Jwt;
using Acd_Case_Data.Repositories.Interfaces;
using Adc_Case_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Acd_Case_Business.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepositories _userRepository;
        private readonly JwtTokenService _jwtTokenService;

        public UserServices(IUserRepositories userRepository)
        {
            _userRepository = userRepository;
            _jwtTokenService = new JwtTokenService();
        }

        public async Task RegisterUserAsync(UserRegisterDto userDto)
        {
            var user = new User
            {
                UserName = userDto.UserName,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Password = userDto.Password,
                Role = "User", 
                Email = userDto.Email
            };
            await _userRepository.AddUserAsync(user);
        }

        public async Task RegisterAdminAsync(UserRegisterDto userDto)
        {
            var user = new User
            {
                UserName = userDto.UserName,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Password = userDto.Password,
                Role = "Admin", 
                Email = userDto.Email
            };
            await _userRepository.AddUserAsync(user);
        }

        public async Task<IEnumerable<UserReadDto>> GetUsersAsync()
        {
            var allUsers = await _userRepository.GetAllUsersAsync();

            return allUsers
                .Select(u => new UserReadDto
                {
                    UserName = u.UserName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Role = u.Role,
                    Email = u.Email
                });
        }

        public async Task<string> LoginAsync(UserLoginDto dto)
        {
            // Kullanıcıyı bul
            var users = await _userRepository.GetAllUsersAsync();
            var user = users.FirstOrDefault(u => u.UserName == dto.UserName && u.Password == dto.Password);

            if (user == null)
            {
                throw new Exception("Kullanıcı adı veya şifre hatalı!");
            }

            System.Diagnostics.Debug.WriteLine($"Login - UserName: {user.UserName}, Role: {user.Role}");

            var tokenService = new JwtTokenService();
            var token = tokenService.GenerateToken(user);

            return token;
        }

        public async Task UpdateUserAsync(int id, UserUpdateDto userDto)
        {
            var user = new User
            {
                Id = id,
                UserName = userDto.UserName,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Password = userDto.Password,
                Role = userDto.Role,
                Email = userDto.Email
            };
            await _userRepository.UpdateUserAsync(user);
        }
    }
}
