using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenancy.API.ApiResponses;
using MultiTenancy.Core.ServiceContracts;
using MultiTenancy.Services.Dtos.ProductDto;
using MultiTenancy.Services.ViewModels;

namespace MultiTenancy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProducts()
        {
            var result = await _productService.GetProductsAsync();
            if (!result.Success)
                return Ok(ApiResponse<List<ProductViewModel>>.Failure(result.Message, result.StatusCode));

            return Ok(ApiResponse<List<ProductViewModel>>.SuccessResponse(result.Data, result.StatusCode, result.Message));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var result = await _productService.CreateProductAsync(dto);
            if (!result.Success)
                return Ok(ApiResponse<bool>.Failure(result.Message, result.StatusCode));

            return Ok(ApiResponse<bool>.SuccessResponse(result.Data, result.StatusCode, result.Message));
        }
    }
}
