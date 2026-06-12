namespace OfferAndDemand.Domain.Entities;

public class User:BaseEntity
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Mobile { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? CompanyName { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<DemandRequest> DemandRequests { get; set; } = new List<DemandRequest>();

    public virtual ICollection<Category> CreatedCategories { get; set; } = new List<Category>();

}