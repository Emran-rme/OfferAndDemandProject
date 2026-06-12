namespace OfferAndDemand.Application.DTOs.Auth;

public class AuthResponseDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Mobile { get; set; } = default!;
    public List<string> Roles { get; set; } = new();
    public string Token { get; set; } = default!;
}