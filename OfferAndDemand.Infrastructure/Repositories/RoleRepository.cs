using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;

    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(x => x.RoleName == roleName, cancellationToken);
    }

    public async Task<List<Role>> GetByNamesAsync(List<string> roleNames, CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .Where(x => roleNames.Contains(x.RoleName))
            .ToListAsync(cancellationToken);
    }
}