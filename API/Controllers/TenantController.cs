using Microsoft.AspNetCore.Mvc;
using MultiTenancy.API.ApiResponses;
using MultiTenancy.Core.ServiceContacts;
using MultiTenancy.Services.Dtos;
using MultiTenancy.Services.Dtos.AccountDtos;

namespace MultiTenancy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : ControllerBase
    {
        private readonly ITenantService _tenantService;

        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        // ✅ Register new company
        [HttpPost("register")]
        public async Task<IActionResult> RegisterCompany(AddTenantDto dto)
        {
            var result = await _tenantService.RegisterCompanyAsync(dto.CompanyName, dto.Email, dto.Password);
            if (!result.Success)
                return Ok(ApiResponse<bool>.Failure(result.Message, result.StatusCode));

            return Ok(ApiResponse<bool>.SuccessResponse(result.Data, result.StatusCode, result.Message));
        }

        [HttpPost("Login")]
        public async Task<IActionResult> LoginCompany(LoginDto dto)
        {
            var result = await _tenantService.LoginTenantAsync(dto);
            if (!result.Success)
                return Ok(ApiResponse<AuthModel>.Failure(result.Message, result.StatusCode));

            return Ok(ApiResponse<AuthModel>.SuccessResponse(result.Data, result.StatusCode, result.Message));
        }

    }
}
