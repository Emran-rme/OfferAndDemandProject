using OfferAndDemand.Application.DTOs.Demand;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Application.Interfaces.Demand;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Services.Demand;

public class DemandRequestService : IDemandRequestService
{
    private readonly IDemandRequestRepository _repository;
    private readonly ICurrentUserService _currentUserService;

    public DemandRequestService(
        IDemandRequestRepository repository,
        ICurrentUserService currentUserService)
    {
        _repository = repository;
        _currentUserService = currentUserService;
    }

    public async Task<List<DemandRequestDto>> GetMyRequestsAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        var requests = await _repository.GetByUserAsync(
            _currentUserService.UserId.Value,
            cancellationToken);

        return requests.Select(r => new DemandRequestDto
        {
            DemandRequestId = r.DemandRequestId,
            ProductId = r.ProductId,
            Quantity = r.Quantity,
            Description = r.Description,
            Status = r.Status
        }).ToList();
    }

    public async Task<DemandRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var request = await _repository.GetByIdAsync(id, cancellationToken);
        if (request is null) return null;

        if (request.UserId != _currentUserService.UserId)
            throw new UnauthorizedAccessException("Access denied.");

        return new DemandRequestDto
        {
            DemandRequestId = request.DemandRequestId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            Description = request.Description,
            Status = request.Status
        };
    }

    public async Task<DemandRequestDto> CreateAsync(CreateDemandRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User not authenticated.");

        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var request = new DemandRequest
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            Description = dto.Description,
            UserId = _currentUserService.UserId.Value,
            Status = "Pending"
        };

        await _repository.AddAsync(request, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new DemandRequestDto
        {
            DemandRequestId = request.DemandRequestId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            Description = request.Description,
            Status = request.Status
        };
    }
}