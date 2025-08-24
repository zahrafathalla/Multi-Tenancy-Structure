using Microsoft.EntityFrameworkCore;
using MultiTenancy.Data.Entities;
using MultiTenancy.Repository.Context;

namespace MultiTenancy.Repository
{
    public class TenantService
    {
        private readonly MasterDbContext _masterDb;

        public TenantService(MasterDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        public async Task<Tenant> RegisterCompanyAsync(string companyName)
        {
            // Create unique DB name
            var dbName = $"Tenant_{companyName}_{Guid.NewGuid()}";
            var connectionString = $"Server=.;Database={dbName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

            // Create tenant database
            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(connectionString).Options;

            using (var tenantDb = new TenantDbContext(options))
            {
                //tenantDb.Database.EnsureCreated(); // Create DB + schema
                await tenantDb.Database.MigrateAsync();
            }

            // Save in Master DB
            var tenant = new Tenant
            {
                CompanyName = companyName,
                ConnectionString = connectionString,
            };

            _masterDb.Tenants.Add(tenant);
            await _masterDb.SaveChangesAsync();

            return tenant;
        }
    }

}
