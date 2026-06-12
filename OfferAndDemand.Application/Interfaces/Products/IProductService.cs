using OfferAndDemand.Application.DTOs.Products;

namespace OfferAndDemand.Application.Interfaces.Products;

public interface IProductService
{
    Task<List<ProductListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<ProductDto>> GetMyProductsAsync(CancellationToken cancellationToken = default);
    Task<ProductDto?> GetMyProductByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}