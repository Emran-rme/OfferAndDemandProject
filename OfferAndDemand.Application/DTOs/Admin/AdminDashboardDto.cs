namespace OfferAndDemand.Application.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int TotalSuppliers { get; set; }
    public int TotalDemanders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int TotalCategories { get; set; }
}