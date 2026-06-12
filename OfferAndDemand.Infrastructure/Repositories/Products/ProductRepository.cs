using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces.Products;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories.Products;

public class ProductRepository: IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id, cancellationToken);
    }

    public async Task<List<Product>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Where(p => p.UserId == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdForUserAsync(int id, int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id && p.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task<bool> ExistsByNameForUserAsync(string productName, int userId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(p => p.UserId == userId && p.ProductName == productName, cancellationToken);
    }

    public async Task<bool> ExistsByNameForUserExceptIdAsync(string productName, int userId, int productId, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AnyAsync(p => p.UserId == userId && p.ProductName == productName && p.ProductId != productId, cancellationToken);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryId == categoryId, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
