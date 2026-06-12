namespace OfferAndDemand.Application.DTOs.Auth;

public class LoginRequestDto
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}