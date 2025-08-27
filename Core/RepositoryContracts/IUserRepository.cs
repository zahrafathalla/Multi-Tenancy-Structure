using MultiTenancy.Core.Entities.Master;

namespace MultiTenancy.Core.RepositoryContracts
{
    public interface IUserRepository
    {
        Task<User?> GetByPhoneNumberAsync(string phoneNumber);
        Task<List<User>> GetUsersInRoleAsync(string roleName);
        Task<bool> CreateUserAsync(User user, string passwordHash);
        Task<bool> CreateUserAsync(User user);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(User user);
        Task<IList<string>> GetUserRolesAsync(int userid);
        Task<bool> AddUserToRoleAsync(User user, string role);
        Task<bool> RemoveUserFromRoleAsync(User user, string role);
        Task<bool> CheckPasswordAsync(User user, string password);
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<bool> ValidatePasswordAsync(string password);
        Task<User?> GetByUserNameNoTrackingAsync(string userName);
        Task<User?> GetByEmailNoTrackingAsync(string email);
    }
}
