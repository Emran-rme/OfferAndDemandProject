using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IEnumerable<string> roles);

}