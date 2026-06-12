namespace OfferAndDemand.Domain.Entities;

public class DemandRequest:BaseEntity
{
    public int DemandRequestId { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = "PENDING";
}