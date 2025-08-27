using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities.Master;
using MultiTenancy.Core.RepositoryContracts;
using MultiTenancy.Repository.Context;
using MultiTenancy.Services.Helper;

namespace MultiTenancy.Repository.MasterRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly MasterDbContext _context;

        public UserRepository(MasterDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber && !u.IsDeleted);

        }

        public async Task<List<User>> GetUsersInRoleAsync(string roleName)
        {
            return await _context.Users
               .Include(u => u.Role)
               .Where(u => u.Role.Name == roleName && !u.IsDeleted)
               .ToListAsync();
        }


        public async Task<bool> CreateUserAsync(User user, string passwordHash)
        {
            user.PasswordHash = passwordHash;
            _context.Users.Add(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.Tenant).Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);

        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUserAsync(User user)
        {
            user.IsDeleted = true;
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IList<string>> GetUserRolesAsync(int userid)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userid);
            return new List<string> { user.Role.Name };

        }

        public async Task<bool> AddUserToRoleAsync(User user, string role)
        {
            var dbRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == role);
            if (dbRole == null) return false;

            user.RoleId = dbRole.Id;
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveUserFromRoleAsync(User user, string role)
        {
            if (user.Role?.Name == role)
            {
                user.RoleId = 0;
                _context.Users.Update(user);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }

        public Task<bool> CheckPasswordAsync(User user, string password)
        {

            return Task.FromResult(PasswordHasher.checkPassword(password, user.PasswordHash));
        }

        public async Task<User?> GetUserByUserNameAsync(string userName)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName && !u.IsDeleted);

        }

        public Task<bool> ValidatePasswordAsync(string password)
        {
            // Custom rules instead of Identity (length, regex, etc.)
            return Task.FromResult(!string.IsNullOrWhiteSpace(password) && password.Length >= 6);
        }

        public async Task<User?> GetByUserNameNoTrackingAsync(string userName)
        {
            return await _context.Users.AsNoTracking()
                  .FirstOrDefaultAsync(u => u.UserName == userName && !u.IsDeleted);
        }


        public async Task<User?> GetByEmailNoTrackingAsync(string email)
        {
            return await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }

    }

}
