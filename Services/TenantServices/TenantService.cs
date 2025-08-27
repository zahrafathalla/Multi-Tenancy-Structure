using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities.Master;
using MultiTenancy.Core.RepositoryContracts;
using MultiTenancy.Core.ServiceContacts;
using MultiTenancy.Repository.Context;
using MultiTenancy.Services.Dtos.AccountDtos;
using MultiTenancy.Services.Helper;
using MultiTenancy.Services.ServiceResults;

namespace MultiTenancy.Services.TenantServices
{
    public class TenantService : ITenantService
    {

        private readonly IUserRepository _userRepo;
        private readonly IMasterGenericRepository<Role> _roleRepo;
        private readonly IMasterGenericRepository<Tenant> _tenantRepo;
        private readonly IMasterGenericRepository<RefreshToken> _refreshTokenRepo;

        public TenantService(
            IUserRepository userRepo,
            IMasterGenericRepository<Role> roleRepo,
            IMasterGenericRepository<Tenant> tenantRepo,
            IMasterGenericRepository<RefreshToken> refreshTokenRepo)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
            _tenantRepo = tenantRepo;
            _refreshTokenRepo = refreshTokenRepo;
        }

        public async Task<ServiceResult<bool>> RegisterCompanyAsync(string companyName, string adminEmail, string adminPassword)
        {
            // 1. Create tenant database
            var connectionString = await CreateTenantDatabaseAsync(companyName);

            var tenant = await CreateTenantAsync(companyName, connectionString);

            // 2. Ensure global roles exist
            await EnsureDefaultRolesAsync(tenant.Id);


            // 3. Create owner user
            var ownerUser = await CreateOwnerUserAsync(companyName, adminEmail, adminPassword, tenant.Id);


            // 4. Create tenant record

            return ServiceResult<bool>.SuccessResult(200, true, "Registration Successful");

        }

        private async Task<string> CreateTenantDatabaseAsync(string companyName)
        {
            var safeCompanyName = companyName.Replace(" ", "_");
            var dbName = $"Tenant_{safeCompanyName}";
            var connectionString = $"Server=.;Database={dbName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(connectionString).Options;

            using (var tenantDb = new TenantDbContext(options))
            {
                await tenantDb.Database.MigrateAsync();
            }

            return connectionString;
        }

        private async Task EnsureDefaultRolesAsync(int tenantId)
        {
            var rolesToSeed = new List<string> { "Owner", "Admin", "Member" };
            var existingRoles = _roleRepo.GetAll()
                .Where(r => rolesToSeed.Contains(r.Name) && r.TenantId == tenantId)
                .Select(r => r.Name)
                .ToList();

            foreach (var roleName in rolesToSeed.Except(existingRoles))
            {
                await _roleRepo.AddAsync(new Role
                {
                    Name = roleName,
                    TenantId = tenantId
                });
            }

            await _roleRepo.SaveChangesAsync();
        }

        private async Task<User> CreateOwnerUserAsync(string companyName, string email, string password, int tenantId)
        {
            var ownerRole = await _roleRepo.GetAll()
                .FirstAsync(r => r.Name == "Owner" && r.TenantId == tenantId);

            var ownerUser = new User
            {
                UserName = companyName,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password),
                RoleId = ownerRole.Id,
                TenantId = tenantId,
            };

            await _userRepo.CreateUserAsync(ownerUser);
            return ownerUser;
        }

        private async Task<Tenant> CreateTenantAsync(string companyName, string connectionString)
        {
            var slug = companyName.ToLower().Replace(" ", "_");
            var identifier = $"{slug}_{Guid.NewGuid().ToString("N")[..8]}";
            var tenant = new Tenant
            {
                CompanyName = companyName,
                Identifier = identifier,
                ConnectionString = connectionString,
            };

            await _tenantRepo.AddAsync(tenant);
            await _tenantRepo.SaveChangesAsync();

            return tenant;
        }

        public async Task<ServiceResult<AuthModel>> LoginTenantAsync(LoginDto loginDto)
        {
            // 1️⃣ Find user
            var user = await _userRepo.GetByEmailAsync(loginDto.UsernameOrEmail);
            if (user == null || user.IsDeleted)
                return ServiceResult<AuthModel>.Failure(401, "Invalid credentials");

            // 2️⃣ Verify password
            if (!PasswordHasher.checkPassword(loginDto.Password, user.PasswordHash))
                return ServiceResult<AuthModel>.Failure(401, "Invalid credentials");

            // 3️⃣ Verify tenant
            if (user.Tenant == null || user.Tenant.IsDeleted)
                return ServiceResult<AuthModel>.Failure(403, "Tenant is inactive or deleted");

            // 4️⃣ Roles
            var roles = await _userRepo.GetUserRolesAsync(user.Id);

            // 5️⃣ Generate JWT + Refresh token
            var token = TokenGenerator.GenerateToken(user);
            var refreshToken = TokenGenerator.GenerateRefreshToken();


            user.RefreshTokens.Add(refreshToken);
            await _userRepo.UpdateUserAsync(user);

            var result = BuildAuthModel(user, token, roles, refreshToken.Token);


            return ServiceResult<AuthModel>.SuccessResult(200, result, "Login successful");
        }

        private AuthModel BuildAuthModel(User user, string? jwt, IEnumerable<string>? roles, string? refreshToken)
        {
            return new AuthModel
            {
                UserId = user.Id.ToString(),
                Email = user.Email,
                UserName = user.UserName,
                Roles = roles,
                AccessToken = jwt,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(TokenGenerator.options.ExpiryMinutes),
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = user.RefreshTokens.LastOrDefault()?.ExpiresOn,
                IsEmailConfirmed = user.IsEmailVerified,
                TenantId = user.TenantId,
                TenantIdentifier = user.Tenant.Identifier
            };
        }
        public async Task<ServiceResult<AuthModel>> ValidateRefreshTokenAndGenerateNewAsync(string userId, string refreshToken)
        {
            // 1️⃣ Validate user
            var user = await _userRepo.GetByIdAsync(int.Parse(userId));
            if (user == null || user.IsDeleted)
                return ServiceResult<AuthModel>.Failure(404, "User not found");

            // 2️⃣ Find refresh token
            var storedToken = await _refreshTokenRepo.GetAll()
                .FirstOrDefaultAsync(t => t.Token == refreshToken && t.UserId == user.Id);

            if (storedToken == null || !storedToken.IsActive)
            {
                if (storedToken != null)
                {
                    storedToken.RevokedOn = DateTime.UtcNow;
                    storedToken.UpdatedAt = DateTime.UtcNow;
                    _refreshTokenRepo.Update(storedToken);
                    await _refreshTokenRepo.SaveChangesAsync();
                }
                return ServiceResult<AuthModel>.Failure(400, "Invalid or expired refresh token");
            }

            // 3️⃣ Check against last logout
            if (user.LastLogoutAt.HasValue && storedToken.CreatedAt < user.LastLogoutAt.Value)
            {
                storedToken.RevokedOn = DateTime.UtcNow;
                storedToken.UpdatedAt = DateTime.UtcNow;
                _refreshTokenRepo.Update(storedToken);
                await _refreshTokenRepo.SaveChangesAsync();

                return ServiceResult<AuthModel>.Failure(401, "Session expired, please login again");
            }

            // 4️⃣ Generate new JWT
            var jwtToken = TokenGenerator.GenerateToken(user);
            var roles = await _userRepo.GetUserRolesAsync(user.Id);

            // 5️⃣ Rotate refresh token
            storedToken.RevokedOn = DateTime.UtcNow;
            storedToken.UpdatedAt = DateTime.UtcNow;

            var newRefreshToken = TokenGenerator.GenerateRefreshToken();
            newRefreshToken.UserId = user.Id;
            newRefreshToken.CreatedAt = DateTime.UtcNow;
            newRefreshToken.UpdatedAt = DateTime.UtcNow;

            await _refreshTokenRepo.AddAsync(newRefreshToken);
            await _refreshTokenRepo.SaveChangesAsync();

            var result = BuildAuthModel(user, jwtToken, roles, newRefreshToken.Token);

            return ServiceResult<AuthModel>.SuccessResult(200, result, "Login successful");
        }
    }

}
