using OfferAndDemand.Application.DTOs.SupplierRequests;

namespace OfferAndDemand.Application.Interfaces.SupplierRequest;

public interface ISupplierRequestService
{
    Task<List<SupplierDemandRequestDto>> GetRequestsForMyProductsAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(int id, UpdateDemandRequestStatusDto dto, CancellationToken cancellationToken = default);

}