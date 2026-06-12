using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces.Categories;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories.Categories;

public class CategoryRepository:ICategoryRepository
{
     private readonly AppDbContext _context;
    
        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }
    
        public async Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync(cancellationToken);
        }
    
        public async Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);
        }
    
        public async Task<bool> ExistsByNameAsync(string categoryName, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryName == categoryName, cancellationToken);
        }
    
        public async Task<bool> ExistsByLinkAsync(string categoryLink, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryLink == categoryLink, cancellationToken);
        }
    
        public async Task<bool> ExistsByIdAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId, cancellationToken);
        }
    
        public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
        {
            await _context.Categories.AddAsync(category, cancellationToken);
        }
    
        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }
    
        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }
    
        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
}