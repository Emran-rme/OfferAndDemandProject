using OfferAndDemand.Application.DTOs.Products;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Application.Interfaces.Products;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ICurrentUserService _currentUserService;

    public ProductService(
        IProductRepository repository,
        ICurrentUserService currentUserService)
    {
        _repository = repository;
        _currentUserService = currentUserService;
    }

    public async Task<List<ProductListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        return products.Select(p => new ProductListItemDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            Stock = p.Stock,
            ImageUrl = p.ImageUrl,
            CategoryId = p.CategoryId
        }).ToList();
    }
    
    public async Task<List<ProductDto>> GetMyProductsAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var products = await _repository.GetByUserAsync(_currentUserService.UserId.Value, cancellationToken);

        return products.Select(p => new ProductDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            ImageUrl = p.ImageUrl,
            CategoryId = p.CategoryId
        }).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var product = await _repository.GetByIdForUserAsync(id, _currentUserService.UserId.Value, cancellationToken);
        if (product is null)
            return null;

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        };
    }

    public async Task<ProductDto?> GetMyProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var product = await _repository.GetByIdForUserAsync(id, _currentUserService.UserId.Value, cancellationToken);
        if (product is null)
            return null;

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        };
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        if (string.IsNullOrWhiteSpace(dto.ProductName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (dto.Stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new ArgumentException("Selected category does not exist.");

        var exists = await _repository.ExistsByNameForUserAsync(dto.ProductName, _currentUserService.UserId.Value, cancellationToken);
        if (exists)
            throw new InvalidOperationException("You already have a product with this name.");

        var product = new Product
        {
            ProductName = dto.ProductName,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId,
            UserId = _currentUserService.UserId.Value
        };

        await _repository.AddAsync(product, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        };
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var product = await _repository.GetByIdForUserAsync(id, _currentUserService.UserId.Value, cancellationToken);
        if (product is null)
            throw new KeyNotFoundException("Product not found.");

        if (string.IsNullOrWhiteSpace(dto.ProductName))
            throw new ArgumentException("Product name is required.");

        if (dto.Price < 0)
            throw new ArgumentException("Price cannot be negative.");

        if (dto.Stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new ArgumentException("Selected category does not exist.");

        product.ProductName = dto.ProductName;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;

        _repository.Update(product);
        await _repository.SaveChangesAsync(cancellationToken);

        return new ProductDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        };
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var product = await _repository.GetByIdForUserAsync(id, _currentUserService.UserId.Value, cancellationToken);
        if (product is null)
            throw new KeyNotFoundException("Product not found.");

        _repository.Delete(product);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}