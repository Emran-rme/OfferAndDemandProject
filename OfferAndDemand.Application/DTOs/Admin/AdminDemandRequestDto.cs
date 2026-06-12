namespace OfferAndDemand.Application.DTOs.Admin;

public class AdminDemandRequestDto
{
    public int DemandRequestId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int DemanderId { get; set; }
    public string DemanderName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}