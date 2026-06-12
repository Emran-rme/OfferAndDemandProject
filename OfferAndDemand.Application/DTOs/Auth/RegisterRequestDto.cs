using OfferAndDemand.Application.Enums;

namespace OfferAndDemand.Application.DTOs.Auth;

public class RegisterRequestDto
{
    public string FullName { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Mobile { get; set; } = default!;
    public string? Email { get; set; }
    public string Password { get; set; } = default!;
    public string? Address { get; set; }
    public string? CompanyName { get; set; }
    public UserType UserType { get; set; }
}