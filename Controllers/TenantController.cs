using Microsoft.AspNetCore.Mvc;
using MultiTenancy.Repository;

namespace MultiTenancy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : ControllerBase
    {
        private readonly TenantService _tenantService;
        private readonly ITenantDbContextFactory _tenantFactory;

        public TenantController(TenantService tenantService, ITenantDbContextFactory tenantFactory)
        {
            _tenantService = tenantService;
            _tenantFactory = tenantFactory;
        }

        // ✅ Register new company
        [HttpPost("register")]
        public async Task<IActionResult> RegisterCompany(string companyName)
        {
            var tenant = await _tenantService.RegisterCompanyAsync(companyName);
            return Ok(tenant);
        }

    }
}
