using OfferAndDemand.Application.DTOs.Categories;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Application.Interfaces.Categories;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Services.Categories;

public class CategoryService:ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public CategoryService(
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);

        return categories.Select(c => new CategoryDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            CategoryLink = c.CategoryLink,
            ParentCategoryId = c.ParentCategoryId
        }).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
            return null;

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            CategoryLink = category.CategoryLink,
            ParentCategoryId = category.ParentCategoryId
        };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User is not authenticated.");

        if (string.IsNullOrWhiteSpace(request.CategoryName))
            throw new ArgumentException("Category name is required.");

        if (string.IsNullOrWhiteSpace(request.CategoryLink))
            throw new ArgumentException("Category link is required.");

        if (await _categoryRepository.ExistsByNameAsync(request.CategoryName.Trim(), cancellationToken))
            throw new Exception("Category name already exists.");

        if (await _categoryRepository.ExistsByLinkAsync(request.CategoryLink.Trim(), cancellationToken))
            throw new Exception("Category link already exists.");

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await _categoryRepository.ExistsByIdAsync(request.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
                throw new Exception("Parent category not found.");
        }

        var category = new Category
        {
            CategoryName = request.CategoryName.Trim(),
            CategoryLink = request.CategoryLink.Trim(),
            ParentCategoryId = request.ParentCategoryId,
            CreatedByUserId = _currentUserService.UserId.Value
        };

        await _categoryRepository.AddAsync(category, cancellationToken);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            CategoryLink = category.CategoryLink,
            ParentCategoryId = category.ParentCategoryId
        };
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
            throw new Exception("Category not found.");

        if (string.IsNullOrWhiteSpace(request.CategoryName))
            throw new ArgumentException("Category name is required.");

        if (string.IsNullOrWhiteSpace(request.CategoryLink))
            throw new ArgumentException("Category link is required.");

        if (request.ParentCategoryId == id)
            throw new Exception("A category cannot be its own parent.");

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await _categoryRepository.ExistsByIdAsync(request.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
                throw new Exception("Parent category not found.");
        }

        category.CategoryName = request.CategoryName.Trim();
        category.CategoryLink = request.CategoryLink.Trim();
        category.ParentCategoryId = request.ParentCategoryId;

        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            CategoryLink = category.CategoryLink,
            ParentCategoryId = category.ParentCategoryId
        };
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
            throw new Exception("Category not found.");

        _categoryRepository.Delete(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);
    }
}