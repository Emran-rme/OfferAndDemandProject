namespace OfferAndDemand.Application.DTOs.Categories;

public class CreateCategoryRequestDto
{
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryLink { get; set; } = string.Empty;
    public int? ParentCategoryId { get; set; }
}