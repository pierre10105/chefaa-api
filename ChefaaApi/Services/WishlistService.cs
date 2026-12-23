using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IWishlistService
{
    Task<List<int>> GetIdsAsync(int userId);
    Task<List<ProductDto>> GetProductsAsync(int userId);
    Task<ServiceResult<bool>> AddAsync(int userId, int productId);
    Task<ServiceResult<bool>> RemoveAsync(int userId, int productId);
}

public class WishlistService : IWishlistService
{
    private readonly AppDbContext _db;

    public WishlistService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<int>> GetIdsAsync(int userId)
    {
        return await _db.WishlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .Select(w => w.ProductId)
            .ToListAsync();
    }

    public async Task<List<ProductDto>> GetProductsAsync(int userId)
    {
        return await _db.WishlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .Select(w => new ProductDto
            {
                ProductId = w.Product!.ProductId,
                Name = w.Product.Name,
                ActiveIngredient = w.Product.ActiveIngredient,
                Price = w.Product.Price,
                StockQuantity = w.Product.StockQuantity,
                ImageUrl = w.Product.ImageUrl,
                CategoryId = w.Product.CategoryId,
                CategoryName = w.Product.Category!.Name,
                RequiresPrescription = w.Product.Category.RequiresPrescription,
                AverageRating = ReviewService.RoundAverage(_db.Reviews
                    .Where(r => r.ProductId == w.ProductId)
                    .Average(r => (double?)r.Rating)),
                ReviewCount = _db.Reviews.Count(r => r.ProductId == w.ProductId),
                SupplierId = w.Product.SupplierId,
                SupplierName = w.Product.Supplier != null ? w.Product.Supplier.Name : null
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<bool>> AddAsync(int userId, int productId)
    {
        var productExists = await _db.Products.AnyAsync(p => p.ProductId == productId);
        if (!productExists)
            return ServiceResult<bool>.Fail("Product not found.", 404);

        var alreadySaved = await _db.WishlistItems
            .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        if (alreadySaved)
            return ServiceResult<bool>.Ok(true);

        _db.WishlistItems.Add(new WishlistItem { UserId = userId, ProductId = productId });
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> RemoveAsync(int userId, int productId)
    {
        var item = await _db.WishlistItems
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

        if (item != null)
        {
            _db.WishlistItems.Remove(item);
            await _db.SaveChangesAsync();
        }
        return ServiceResult<bool>.Ok(true);
    }
}