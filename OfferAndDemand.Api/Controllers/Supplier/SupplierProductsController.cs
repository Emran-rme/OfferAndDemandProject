using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferAndDemand.Application.DTOs.Products;
using OfferAndDemand.Application.Interfaces.Products;
using OfferAndDemand.Domain.Constants;

namespace OfferAndDemand.Api.Controllers.Supplier;


[ApiController]
[Route("api/supplier/products")]
[Authorize(Roles = RoleNames.SUPPLIER)]
public class SupplierProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public SupplierProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("my-products")]
    public async Task<IActionResult> GetMyProducts(CancellationToken cancellationToken)
    {
        var result = await _productService.GetMyProductsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        if (result is null)
            return NotFound(new { message = "Product not found." });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _productService.UpdateAsync(id, dto, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, cancellationToken);
        return Ok(new { message = "Product deleted successfully." });
    }
}