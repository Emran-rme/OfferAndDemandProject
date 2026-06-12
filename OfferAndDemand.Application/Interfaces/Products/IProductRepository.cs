using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces.Products;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);


    Task<List<Product>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdForUserAsync(int id, int userId, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    void Update(Product product);
    void Delete(Product product);
    Task<bool> ExistsByNameForUserAsync(string productName, int userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameForUserExceptIdAsync(string productName, int userId, int productId, CancellationToken cancellationToken = default);

    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default);
  
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}