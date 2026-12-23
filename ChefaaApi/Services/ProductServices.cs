using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(string? search, int? categoryId, int page, int pageSize);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<List<ProductDto>> GetBestSellersAsync(int take);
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
                ReviewCount = _db.Reviews.Count(r => r.ProductId == p.ProductId),
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null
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
                ReviewCount = _db.Reviews.Count(r => r.ProductId == p.ProductId),
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProductDto>> GetBestSellersAsync(int take)
    {
        take = Math.Clamp(take, 1, 20);

        var sales = _db.OrderItems
            .Where(i => i.Order!.Status != OrderStatus.Cancelled)
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, UnitsSold = g.Sum(i => i.Quantity) });

        var ratings = _db.Reviews
            .GroupBy(r => r.ProductId)
            .Select(g => new { ProductId = g.Key, Average = g.Average(r => (double)r.Rating), Count = g.Count() });

        var query =
            from p in _db.Products.AsNoTracking()
            join s in sales on p.ProductId equals s.ProductId into ps
            from s in ps.DefaultIfEmpty()
            join r in ratings on p.ProductId equals r.ProductId into pr
            from r in pr.DefaultIfEmpty()
            select new
            {
                Product = p,
                UnitsSold = (int?)s!.UnitsSold ?? 0,
                Average = (double?)r!.Average,
                ReviewCount = (int?)r!.Count ?? 0
            };

        // One query covers both cases: sold products rank first by units then name,
        // and any slots left over go to in-stock unsold products by rating then name
        return await query
            .Where(x => x.UnitsSold > 0 || x.Product.StockQuantity > 0)
            .OrderByDescending(x => x.UnitsSold)
            .ThenByDescending(x => x.UnitsSold > 0 ? 0 : x.Average ?? 0)
            .ThenBy(x => x.Product.Name)
            .Take(take)
            .Select(x => new ProductDto
            {
                ProductId = x.Product.ProductId,
                Name = x.Product.Name,
                ActiveIngredient = x.Product.ActiveIngredient,
                Price = x.Product.Price,
                StockQuantity = x.Product.StockQuantity,
                ImageUrl = x.Product.ImageUrl,
                CategoryId = x.Product.CategoryId,
                CategoryName = x.Product.Category!.Name,
                RequiresPrescription = x.Product.Category!.RequiresPrescription,
                AverageRating = ReviewService.RoundAverage(x.Average),
                ReviewCount = x.ReviewCount,
                SupplierId = x.Product.SupplierId,
                SupplierName = x.Product.Supplier != null ? x.Product.Supplier.Name : null,
                UnitsSold = x.UnitsSold
            })
            .ToListAsync();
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