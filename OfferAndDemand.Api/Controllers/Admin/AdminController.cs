using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferAndDemand.Application.Interfaces.Admin;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Api.Controllers.Admin;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = RoleNames.ADMIN)]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetDashboardAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetUsersAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetAllRequests(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetRequestsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetAllProducts(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetProductsAsync(cancellationToken);
        return Ok(result);
    }
    
    
}