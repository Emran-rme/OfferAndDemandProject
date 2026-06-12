namespace OfferAndDemand.Application.DTOs.Auth;

public class CurrentUserDto
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? FullName { get; set; }
    public string? Mobile { get; set; }
    public List<string> Roles { get; set; } = new();
}