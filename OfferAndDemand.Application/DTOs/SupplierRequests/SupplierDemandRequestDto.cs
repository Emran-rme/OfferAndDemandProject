namespace OfferAndDemand.Application.DTOs.SupplierRequests;

public class SupplierDemandRequestDto
{
    public int DemandRequestId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
}