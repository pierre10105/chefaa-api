using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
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

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _products.GetProductByIdAsync(id);
        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }
}