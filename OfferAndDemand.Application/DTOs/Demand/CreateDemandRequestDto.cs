namespace OfferAndDemand.Application.DTOs.Demand;

public class CreateDemandRequestDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
}