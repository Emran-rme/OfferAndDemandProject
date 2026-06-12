namespace OfferAndDemand.Domain.Entities;

public class BaseEntity
{
    public DateTime CreatedAt { get; private set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; private set; }
    public string? CreatedUser { get; private set; }
    public string? UpdatedUser { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; } = false;

    public void SetCreatedUser(string user)
    {
        CreatedUser = user;
    }

    public void UpdateAudit(string user)
    {
        UpdatedAt = DateTime.Now;
        UpdatedUser = user;
    }

    public void Delete(string user)
    {
        IsDeleted = true;
        IsActive = false;
        UpdatedAt = DateTime.Now;
        UpdatedUser = user;
    }

    public void Restore(string user)
    {
        IsDeleted = false;
        IsActive = true;
        UpdatedAt = DateTime.Now;
        UpdatedUser = user;
    }
}