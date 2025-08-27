using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities.Tenants;
using MultiTenancy.Core.RepositoryContracts;
using MultiTenancy.Core.ServiceContracts;
using MultiTenancy.Services.Dtos.ProductDto;
using MultiTenancy.Services.ServiceResults;
using MultiTenancy.Services.ViewModels;

namespace MultiTenancy.Services.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly ITenantRepository<Product> _productRepo;

        public ProductService(ITenantRepository<Product> productRepo)
        {
            _productRepo = productRepo;
        }


        public async Task<ServiceResult<List<ProductViewModel>>> GetProductsAsync()
        {
            var products = await _productRepo.GetAll()
                .Where(p => !p.IsDeleted)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync();

            return ServiceResult<List<ProductViewModel>>.SuccessResult(200, products, "Products retrieved successfully");
        }

        public async Task<ServiceResult<bool>> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock
            };

            await _productRepo.AddAsync(product);
            await _productRepo.SaveChangesAsync();


            return ServiceResult<bool>.SuccessResult(201, true, "Product created successfully");
        }
    }
}
