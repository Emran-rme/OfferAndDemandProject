namespace OfferAndDemand.Domain.Entities;

public class Category:BaseEntity
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string CategoryLink { get; set; } = string.Empty;

    public int? ParentCategoryId { get; set; }
    public virtual Category? ParentCategory { get; set; }

    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();

    public int CreatedByUserId { get; set; }
    public virtual User CreatedByUser { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

}