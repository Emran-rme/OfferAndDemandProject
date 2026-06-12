using OfferAndDemand.Application.DTOs.Demand;

namespace OfferAndDemand.Application.Interfaces.Demand;

public interface IDemandRequestService
{
    Task<List<DemandRequestDto>> GetMyRequestsAsync(CancellationToken cancellationToken = default);
    Task<DemandRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DemandRequestDto> CreateAsync(CreateDemandRequestDto dto, CancellationToken cancellationToken = default);
}