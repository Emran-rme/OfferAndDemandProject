using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferAndDemand.Application.DTOs.Warehouse;
using OfferAndDemand.Application.Interfaces.Warehouse;

namespace OfferAndDemand.Api.Controllers.Warehouses;

[ApiController]
[Route("api/warehouses")]
[Authorize]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _service;

    public WarehousesController(IWarehouseService service)
    {
        _service = service;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyWarehouses(CancellationToken cancellationToken)
    {
        var result = await _service.GetMyWarehousesAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateWarehouseDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}/items")]
    public async Task<IActionResult> GetItems(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetItemsAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(
        [FromBody] TransferProductDto dto,
        CancellationToken cancellationToken)
    {
        await _service.TransferProductAsync(dto, cancellationToken);
        return Ok(new { message = "Transfer completed." });
    }
}