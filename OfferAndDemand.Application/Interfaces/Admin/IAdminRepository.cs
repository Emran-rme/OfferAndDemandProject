using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces.Admin;

public interface IAdminRepository
{
    Task<int> GetTotalUsersCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetTotalProductsCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetTotalRequestsCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetTotalCategoriesCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetUsersCountByRoleAsync(string roleName, CancellationToken cancellationToken = default);
    Task<int> GetRequestsCountByStatusAsync(string status, CancellationToken cancellationToken = default);

    Task<List<User>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<List<DemandRequest>> GetRequestsAsync(CancellationToken cancellationToken = default);
}