
using GuestHouseWebProject.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuestHouseWebProject.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<User> GetUserByEmailOrNameAsync(string nameOrEmail);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(User user);
        Task<bool> SaveChangesAsync();
    }
}
