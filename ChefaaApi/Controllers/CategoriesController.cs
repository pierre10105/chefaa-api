using ChefaaApi.DTOs;
using ChefaaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChefaaApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IProductService _products;

    public CategoriesController(IProductService products)
    {
        _products = products;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        return Ok(await _products.GetCategoriesAsync());
    }
}