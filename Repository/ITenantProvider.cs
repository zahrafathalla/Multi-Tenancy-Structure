namespace MultiTenancy.Repository
{
    public interface ITenantProvider
    {
        string GetConnectionString();
        void SetTenant(string connectionString);
    }
}
