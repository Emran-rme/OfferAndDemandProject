using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces.Categories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string categoryName, CancellationToken cancellationToken = default);
    Task<bool> ExistsByLinkAsync(string categoryLink, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
    void Update(Category category);
    void Delete(Category category);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}