using MultiTenancy.Repository;
using MultiTenancy.Repository.Context;
using System.IdentityModel.Tokens.Jwt;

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
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var handler = new JwtSecurityTokenHandler();

                if (handler.CanReadToken(token))
                {
                    var jwtToken = handler.ReadJwtToken(token);

                    var tenantIdentifier = jwtToken.Claims
                        .FirstOrDefault(c => c.Type == "TenantIdentifier")?.Value;

                    if (!string.IsNullOrEmpty(tenantIdentifier))
                    {
                        var tenant = masterDb.Tenants.FirstOrDefault(t => t.Identifier == tenantIdentifier && !t.IsDeleted);

                        if (tenant != null)
                        {
                            tenantProvider.SetTenant(tenant.ConnectionString);
                        }
                        else
                        {
                            throw new UnauthorizedAccessException("Tenant not found or inactive.");
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}


