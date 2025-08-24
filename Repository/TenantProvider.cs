namespace MultiTenancy.Repository
{
    public class TenantProvider : ITenantProvider
    {
        private string? _connectionString;

        public string GetConnectionString()
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Tenant connection string has not been set.");

            return _connectionString;
        }

        public void SetTenant(string connectionString)
        {
            _connectionString = connectionString;
        }
    }
}
