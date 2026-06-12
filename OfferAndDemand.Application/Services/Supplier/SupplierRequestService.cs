using OfferAndDemand.Application.DTOs.SupplierRequests;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Application.Interfaces.SupplierRequest;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Application.Services.Supplier;

public class SupplierRequestService : ISupplierRequestService
{
    private readonly ISupplierRequestRepository _repository;
    private readonly ICurrentUserService _currentUserService;

    public SupplierRequestService(
        ISupplierRequestRepository repository,
        ICurrentUserService currentUserService)
    {
        _repository = repository;
        _currentUserService = currentUserService;
    }

    public async Task<List<SupplierDemandRequestDto>> GetRequestsForMyProductsAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var requests = await _repository.GetRequestsForSupplierProductsAsync(
            _currentUserService.UserId.Value,
            cancellationToken);

        return requests.Select(r => new SupplierDemandRequestDto
        {
            DemandRequestId = r.DemandRequestId,
            ProductId = r.ProductId,
            ProductName = r.Product.ProductName,
            UserId = r.UserId,
            Quantity = r.Quantity,
            Description = r.Description,
            Status = r.Status
        }).ToList();
    }

    public async Task UpdateStatusAsync(int id, UpdateDemandRequestStatusDto dto, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var request = await _repository.GetByIdWithProductAsync(id, cancellationToken);
        if (request is null)
            throw new KeyNotFoundException("Request not found.");

        if (request.Product.UserId != _currentUserService.UserId.Value)
            throw new UnauthorizedAccessException("Access denied.");

        var allowedStatuses = new[]
        {
            DemandRequestStatuses.PENDING,
            DemandRequestStatuses.APPROVED,
            DemandRequestStatuses.REJECTED
        };
        if (string.IsNullOrWhiteSpace(dto.Status) || !allowedStatuses.Contains(dto.Status))
            throw new ArgumentException("Invalid status.");

        request.Status = dto.Status;

        await _repository.SaveChangesAsync(cancellationToken);
    }
}