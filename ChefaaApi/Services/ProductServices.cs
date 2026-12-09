using ChefaaApi.Data;
using ChefaaApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(string? search, int? categoryId, int page, int pageSize);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<List<CategoryDto>> GetCategoriesAsync();
}

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(
        string? search, int? categoryId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _db.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, term) ||
                EF.Functions.ILike(p.ActiveIngredient, term));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                ActiveIngredient = p.ActiveIngredient,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name,
                RequiresPrescription = p.Category!.RequiresPrescription,
                AverageRating = ReviewService.RoundAverage(_db.Reviews
                    .Where(r => r.ProductId == p.ProductId)
                    .Average(r => (double?)r.Rating)),
                ReviewCount = _db.Reviews.Count(r => r.ProductId == p.ProductId)
            })
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.ProductId == id)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                ActiveIngredient = p.ActiveIngredient,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name,
                RequiresPrescription = p.Category!.RequiresPrescription,
                AverageRating = ReviewService.RoundAverage(_db.Reviews
                    .Where(r => r.ProductId == p.ProductId)
                    .Average(r => (double?)r.Rating)),
                ReviewCount = _db.Reviews.Count(r => r.ProductId == p.ProductId)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                RequiresPrescription = c.RequiresPrescription
            })
            .ToListAsync();
    }
}