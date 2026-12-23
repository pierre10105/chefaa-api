using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;
    private readonly IAdminCatalogService _catalog;

    public ProductsController(IProductService products, IAdminCatalogService catalog)
    {
        _products = products;
        _catalog = catalog;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8)
    {
        return Ok(await _products.GetProductsAsync(search, categoryId, page, pageSize));
    }

    [HttpGet("best-sellers")]
    public async Task<ActionResult<List<ProductDto>>> GetBestSellers([FromQuery] int take = 8)
    {
        return Ok(await _products.GetBestSellersAsync(take));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _products.GetProductByIdAsync(id);
        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] ProductSaveDto dto)
    {
        var result = await _catalog.CreateProductAsync(dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.ProductId }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, [FromBody] ProductSaveDto dto)
    {
        var result = await _catalog.UpdateProductAsync(id, dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var result = await _catalog.DeleteProductAsync(id);
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Error });

        return NoContent();
    }
}