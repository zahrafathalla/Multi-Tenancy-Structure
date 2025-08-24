using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MultiTenancy.Repository.Context
{
    public class TenantDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TenantDbContext>
    {
        public TenantDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();

            // Dummy/template DB ONLY for generating migrations
            optionsBuilder.UseSqlServer(
                "Server=.;Database=Tenant_Template;Trusted_Connection=True;TrustServerCertificate=True");

            return new TenantDbContext(optionsBuilder.Options);
        }
    }
}
