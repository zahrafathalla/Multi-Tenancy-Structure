using MultiTenancy.Repository;
using MultiTenancy.Repository.Context;

namespace MultiTenancy.Middlewares
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider, MasterDbContext masterDb)
        {
            if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var tenantIdValue)
                && int.TryParse(tenantIdValue, out var tenantId))
            {
                var tenant = await masterDb.Tenants.FindAsync(tenantId);
                if (tenant != null)
                {
                    tenantProvider.SetTenant(tenant.ConnectionString);
                }
            }

            await _next(context);
        }
    }

}
