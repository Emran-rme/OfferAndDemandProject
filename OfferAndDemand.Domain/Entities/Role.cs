namespace OfferAndDemand.Domain.Entities;

public class Role:BaseEntity
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}