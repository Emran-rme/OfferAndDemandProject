using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferAndDemand.Application.DTOs.SupplierRequests;
using OfferAndDemand.Application.Interfaces.SupplierRequest;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Api.Controllers.Supplier;

[ApiController]
[Route("api/supplier/requests")]
[Authorize(Roles = RoleNames.SUPPLIER)]
public class SupplierRequestsController : ControllerBase
{
    private readonly ISupplierRequestService _supplierRequestService;

    public SupplierRequestsController(ISupplierRequestService supplierRequestService)
    {
        _supplierRequestService = supplierRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRequestsForMyProducts(CancellationToken cancellationToken)
    {
        var result = await _supplierRequestService.GetRequestsForMyProductsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateDemandRequestStatusDto dto,
        CancellationToken cancellationToken)
    {
        await _supplierRequestService.UpdateStatusAsync(id, dto, cancellationToken);
        return Ok(new { message = "Request status updated successfully." });
    }
}