using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces.Demand;

public interface IDemandRequestRepository
{
    Task<List<DemandRequest>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<DemandRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(DemandRequest request, CancellationToken cancellationToken = default);
    void Update(DemandRequest request);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}