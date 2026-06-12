using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces.Admin;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories.Admin;

public class AdminRepository: IAdminRepository
{
    private readonly AppDbContext _context;

    public AdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetTotalUsersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.CountAsync(cancellationToken);
    }

    public async Task<int> GetTotalProductsCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products.CountAsync(cancellationToken);
    }

    public async Task<int> GetTotalRequestsCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests.CountAsync(cancellationToken);
    }

    public async Task<int> GetTotalCategoriesCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Categories.CountAsync(cancellationToken);
    }

    public async Task<int> GetUsersCountByRoleAsync(string roleName, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .CountAsync(u => u.UserRoles.Any(ur => ur.Role.RoleName == roleName), cancellationToken);
    }
    
    public async Task<int> GetRequestsCountByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .CountAsync(r => r.Status == status, cancellationToken);
    }

    public async Task<List<User>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Include(p => p.User)
            .Include(p => p.Category)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<DemandRequest>> GetRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .Include(r => r.User)
            .Include(r => r.Product)
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}