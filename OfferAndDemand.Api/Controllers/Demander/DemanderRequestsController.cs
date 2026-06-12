using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferAndDemand.Application.DTOs.Demand;
using OfferAndDemand.Application.Interfaces.Demand;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Api.Controllers.Demander;

[ApiController]
[Route("api/demander/requests")]
[Authorize(Roles = RoleNames.DEMANDER)]
public class DemanderRequestsController : ControllerBase
{
    private readonly IDemandRequestService _service;

    public DemanderRequestsController(IDemandRequestService service)
    {
        _service = service;
    }

    [HttpGet("my-requests")]
    public async Task<IActionResult> GetMyRequests(CancellationToken cancellationToken)
    {
        var result = await _service.GetMyRequestsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDemandRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        if (result is null)
            return NotFound(new { message = "Request not found." });

        return Ok(result);
    }
}