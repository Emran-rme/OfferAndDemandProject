using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces.Demand;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories.Demand;

public class DemandRequestRepository: IDemandRequestRepository
{
    private readonly AppDbContext _context;

    public DemandRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DemandRequest>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .Where(r => r.UserId == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<DemandRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .FirstOrDefaultAsync(r => r.DemandRequestId == id, cancellationToken);
    }

    public async Task AddAsync(DemandRequest request, CancellationToken cancellationToken = default)
    {
        await _context.DemandRequests.AddAsync(request, cancellationToken);
    }

    public void Update(DemandRequest request)
    {
        _context.DemandRequests.Update(request);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}