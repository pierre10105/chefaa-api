using ChefaaApi.Data;
using ChefaaApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IAdminStockService
{
    Task<List<ProductDto>> GetLowStockAsync(int threshold);
    Task<ServiceResult<ProductDto>> AddStockAsync(int productId, int quantity);
}

public class AdminStockService : IAdminStockService
{
    private readonly AppDbContext _db;

    public AdminStockService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductDto>> GetLowStockAsync(int threshold)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.StockQuantity <= threshold)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Name)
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
                RequiresPrescription = p.Category!.RequiresPrescription
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<ProductDto>> AddStockAsync(int productId, int quantity)
    {
        if (quantity <= 0)
            return ServiceResult<ProductDto>.Fail("Quantity must be at least 1.");

        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return ServiceResult<ProductDto>.Fail("Product not found.", 404);

        product.StockQuantity += quantity;
        await _db.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok(new ProductDto
        {
            ProductId = product.ProductId,
            Name = product.Name,
            ActiveIngredient = product.ActiveIngredient,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            CategoryName = product.Category!.Name,
            RequiresPrescription = product.Category.RequiresPrescription
        });
    }
}