using OfferAndDemand.Application.DTOs.Admin;
using OfferAndDemand.Application.Interfaces.Admin;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Application.Services.Admin;

public class AdminService: IAdminService
{
    private readonly IAdminRepository _repository;

    public AdminService(IAdminRepository repository)
    {
        _repository = repository;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _repository.GetTotalUsersCountAsync(cancellationToken);
        var totalProducts = await _repository.GetTotalProductsCountAsync(cancellationToken);
        var totalRequests = await _repository.GetTotalRequestsCountAsync(cancellationToken);
        var totalCategories = await _repository.GetTotalCategoriesCountAsync(cancellationToken);

        var totalSuppliers = await _repository.GetUsersCountByRoleAsync(RoleNames.SUPPLIER, cancellationToken);
        var totalDemanders = await _repository.GetUsersCountByRoleAsync(RoleNames.DEMANDER, cancellationToken);

        var pendingRequests = await _repository.GetRequestsCountByStatusAsync(DemandRequestStatuses.PENDING, cancellationToken);
        var approvedRequests = await _repository.GetRequestsCountByStatusAsync(DemandRequestStatuses.APPROVED, cancellationToken);
        var rejectedRequests = await _repository.GetRequestsCountByStatusAsync(DemandRequestStatuses.REJECTED, cancellationToken);

        return new AdminDashboardDto
        {
            TotalUsers = totalUsers,
            TotalProducts = totalProducts,
            TotalRequests = totalRequests,
            TotalCategories = totalCategories,
            TotalSuppliers = totalSuppliers,
            TotalDemanders = totalDemanders,
            PendingRequests = pendingRequests,
            ApprovedRequests = approvedRequests,
            RejectedRequests = rejectedRequests
        };
    }

    public async Task<List<AdminUserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _repository.GetUsersAsync(cancellationToken);

        return users.Select(u => new AdminUserDto
        {
            UserId = u.UserId,
            FullName = u.FullName,
            PhoneNumber = u.Mobile,
            RoleName = u.UserRoles.Select(r => r.Role.RoleName).FirstOrDefault() ?? "",
            CreatedAt = u.CreatedAt
        }).ToList();
    }

    public async Task<List<AdminProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetProductsAsync(cancellationToken);

        return products.Select(p => new AdminProductDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            Stock = p.Stock,
            SupplierId = p.UserId,
            SupplierName = p.User.FullName,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.CategoryName,
            CreatedAt = p.CreatedAt
        }).ToList();
    }

    public async Task<List<AdminDemandRequestDto>> GetRequestsAsync(CancellationToken cancellationToken = default)
    {
        var requests = await _repository.GetRequestsAsync(cancellationToken);

        return requests.Select(r => new AdminDemandRequestDto
        {
            DemandRequestId = r.DemandRequestId,
            ProductId = r.ProductId,
            ProductName = r.Product.ProductName,
            DemanderId = r.UserId,
            DemanderName = r.User.FullName,
            Quantity = r.Quantity,
            Description = r.Description,
            Status = r.Status,
            CreatedAt = r.CreatedAt
        }).ToList();
    }
}