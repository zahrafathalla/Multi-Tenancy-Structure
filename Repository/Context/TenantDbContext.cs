using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities.Tenants;

namespace MultiTenancy.Repository.Context
{
    public class TenantDbContext : DbContext
    {
        public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options)
        {

        }
        // Define your DbSets for tenant-specific entities here
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

    }
}
