using OfferAndDemand.Application.DTOs.Admin;

namespace OfferAndDemand.Application.Interfaces.Admin;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<List<AdminUserDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<List<AdminProductDto>> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<List<AdminDemandRequestDto>> GetRequestsAsync(CancellationToken cancellationToken = default);
}