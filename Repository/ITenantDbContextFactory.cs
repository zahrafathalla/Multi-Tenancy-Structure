using MultiTenancy.Repository.Context;

namespace MultiTenancy.Repository
{
    public interface ITenantDbContextFactory
    {
        TenantDbContext Create(int tenantId);
    }
}
