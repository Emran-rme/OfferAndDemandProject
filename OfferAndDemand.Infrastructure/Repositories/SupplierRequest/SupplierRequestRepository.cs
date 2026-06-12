using Microsoft.EntityFrameworkCore;
using OfferAndDemand.Application.Interfaces.SupplierRequest;
using OfferAndDemand.Domain.Entities;
using OfferAndDemand.Infrastructure.Persistence;

namespace OfferAndDemand.Infrastructure.Repositories.SupplierRequest;

public class SupplierRequestRepository: ISupplierRequestRepository
{
    private readonly AppDbContext _context;

    public SupplierRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DemandRequest>> GetRequestsForSupplierProductsAsync(int supplierUserId, CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .Include(r => r.Product)
            .Where(r => r.Product.UserId == supplierUserId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<DemandRequest?> GetByIdWithProductAsync(int requestId, CancellationToken cancellationToken = default)
    {
        return await _context.DemandRequests
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.DemandRequestId == requestId, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}