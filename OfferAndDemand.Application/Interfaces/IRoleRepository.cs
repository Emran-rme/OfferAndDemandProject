using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default);
    Task<List<Role>> GetByNamesAsync(List<string> roleNames, CancellationToken cancellationToken = default);

}