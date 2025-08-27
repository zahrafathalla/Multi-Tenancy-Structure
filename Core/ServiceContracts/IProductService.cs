using MultiTenancy.Services.Dtos.ProductDto;
using MultiTenancy.Services.ServiceResults;
using MultiTenancy.Services.ViewModels;

namespace MultiTenancy.Core.ServiceContracts
{
    public interface IProductService
    {
        Task<ServiceResult<List<ProductViewModel>>> GetProductsAsync();
        Task<ServiceResult<bool>> CreateProductAsync(CreateProductDto dto);
    }
}
