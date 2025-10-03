using Adc_Case_Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Acd_Case_Data.Repositories.Interfaces
{
    public interface IUserRepositories
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task AddUserAsync(User user);
        Task LoginAsync(string username, string password);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);

    }
}
