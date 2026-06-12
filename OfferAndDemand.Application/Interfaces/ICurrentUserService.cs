namespace OfferAndDemand.Application.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? UserName { get; }
    List<string> Roles { get; }
    bool IsAuthenticated { get; }
}