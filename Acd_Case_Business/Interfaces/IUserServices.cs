using Acd_Case_Business.Dtos.UserDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Acd_Case_Business.Interfaces
{
    public interface IUserServices
    {
        Task RegisterUserAsync(UserRegisterDto userDto);     
        Task RegisterAdminAsync(UserRegisterDto userDto);    
        Task<IEnumerable<UserReadDto>> GetUsersAsync(); 
        Task<string> LoginAsync(UserLoginDto loginDto); 
        Task UpdateUserAsync(int id, UserUpdateDto userDto);
    }
}
