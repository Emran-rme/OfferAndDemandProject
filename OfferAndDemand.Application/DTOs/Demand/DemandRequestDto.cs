namespace OfferAndDemand.Application.DTOs.Demand;

public class DemandRequestDto
{
    public int DemandRequestId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = "Pending";
}