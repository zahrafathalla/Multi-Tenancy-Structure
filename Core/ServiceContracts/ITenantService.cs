using MultiTenancy.Services.Dtos.AccountDtos;
using MultiTenancy.Services.ServiceResults;

namespace MultiTenancy.Core.ServiceContacts
{
    public interface ITenantService
    {
        Task<ServiceResult<bool>> RegisterCompanyAsync(string companyName, string adminEmail, string adminPassword);

        Task<ServiceResult<AuthModel>> LoginTenantAsync(LoginDto loginDto);
    }
}
