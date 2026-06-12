using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces.SupplierRequest;

public interface ISupplierRequestRepository
{
    Task<List<DemandRequest>> GetRequestsForSupplierProductsAsync(int supplierUserId, CancellationToken cancellationToken = default);
    Task<DemandRequest?> GetByIdWithProductAsync(int requestId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}