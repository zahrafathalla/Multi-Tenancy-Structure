using Microsoft.EntityFrameworkCore;
using MultiTenancy.Repository.Context;

namespace MultiTenancy.Repository
{

    //to create tenant db context based on tenant id
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly MasterDbContext _masterDb;

        public TenantDbContextFactory(MasterDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        public TenantDbContext Create(int tenantId)
        {
            var tenant = _masterDb.Tenants.FirstOrDefault(t => t.Id == tenantId);

            if (tenant == null)
                throw new Exception("Tenant not found");

            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(tenant.ConnectionString)
                .Options;

            return new TenantDbContext(options);
        }
    }
}
