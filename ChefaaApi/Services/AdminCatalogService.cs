using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IAdminCatalogService
{
    Task<ServiceResult<ProductDto>> CreateProductAsync(ProductSaveDto dto);
    Task<ServiceResult<ProductDto>> UpdateProductAsync(int id, ProductSaveDto dto);
    Task<ServiceResult<bool>> DeleteProductAsync(int id);
    Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CategorySaveDto dto);
    Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, CategorySaveDto dto);
    Task<ServiceResult<bool>> DeleteCategoryAsync(int id);
}

public class AdminCatalogService : IAdminCatalogService
{
    private readonly AppDbContext _db;

    public AdminCatalogService(AppDbContext db)
    {
        _db = db;
    }

    // ---------- Products ----------

    public async Task<ServiceResult<ProductDto>> CreateProductAsync(ProductSaveDto dto)
    {
        var category = await _db.Categories.FindAsync(dto.CategoryId);
        if (category == null)
            return ServiceResult<ProductDto>.Fail("Category not found.");

        Supplier? supplier = null;
        if (dto.SupplierId.HasValue)
        {
            supplier = await _db.Suppliers.FindAsync(dto.SupplierId.Value);
            if (supplier == null)
                return ServiceResult<ProductDto>.Fail("Supplier not found.");
        }

        var product = new Product
        {
            Name = dto.Name.Trim(),
            ActiveIngredient = dto.ActiveIngredient.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl?.Trim() ?? "",
            CategoryId = dto.CategoryId,
            SupplierId = dto.SupplierId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok(ToProductDto(product, category, supplier));
    }

    public async Task<ServiceResult<ProductDto>> UpdateProductAsync(int id, ProductSaveDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return ServiceResult<ProductDto>.Fail("Product not found.", 404);

        var category = await _db.Categories.FindAsync(dto.CategoryId);
        if (category == null)
            return ServiceResult<ProductDto>.Fail("Category not found.");

        Supplier? supplier = null;
        if (dto.SupplierId.HasValue)
        {
            supplier = await _db.Suppliers.FindAsync(dto.SupplierId.Value);
            if (supplier == null)
                return ServiceResult<ProductDto>.Fail("Supplier not found.");
        }

        product.Name = dto.Name.Trim();
        product.ActiveIngredient = dto.ActiveIngredient.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.ImageUrl = dto.ImageUrl?.Trim() ?? "";
        product.CategoryId = dto.CategoryId;
        product.SupplierId = dto.SupplierId;

        await _db.SaveChangesAsync();

        var result = ToProductDto(product, category, supplier);
        var ratings = _db.Reviews.Where(r => r.ProductId == id);
        result.AverageRating = ReviewService.RoundAverage(await ratings.AverageAsync(r => (double?)r.Rating));
        result.ReviewCount = await ratings.CountAsync();
        return ServiceResult<ProductDto>.Ok(result);
    }

    public async Task<ServiceResult<bool>> DeleteProductAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return ServiceResult<bool>.Fail("Product not found.", 404);

        // Never delete a product that past orders point to
        if (await _db.OrderItems.AnyAsync(i => i.ProductId == id))
            return ServiceResult<bool>.Fail(
                "This product is part of existing orders and can't be deleted. Set its stock to 0 instead.",
                409);

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    // ---------- Categories ----------

    public async Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CategorySaveDto dto)
    {
        var category = new Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim() ?? "",
            RequiresPrescription = dto.RequiresPrescription
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return ServiceResult<CategoryDto>.Ok(ToCategoryDto(category));
    }

    public async Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, CategorySaveDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return ServiceResult<CategoryDto>.Fail("Category not found.", 404);

        category.Name = dto.Name.Trim();
        category.Description = dto.Description?.Trim() ?? "";
        category.RequiresPrescription = dto.RequiresPrescription;

        await _db.SaveChangesAsync();
        return ServiceResult<CategoryDto>.Ok(ToCategoryDto(category));
    }

    public async Task<ServiceResult<bool>> DeleteCategoryAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null)
            return ServiceResult<bool>.Fail("Category not found.", 404);

        if (await _db.Products.AnyAsync(p => p.CategoryId == id))
            return ServiceResult<bool>.Fail(
                "This category still has products. Move or delete them first.", 409);

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    private static ProductDto ToProductDto(Product p, Category c, Supplier? s) => new()
    {
        ProductId = p.ProductId,
        Name = p.Name,
        ActiveIngredient = p.ActiveIngredient,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        ImageUrl = p.ImageUrl,
        CategoryId = p.CategoryId,
        CategoryName = c.Name,
        RequiresPrescription = c.RequiresPrescription,
        SupplierId = p.SupplierId,
        SupplierName = s?.Name
    };

    private static CategoryDto ToCategoryDto(Category c) => new()
    {
        CategoryId = c.CategoryId,
        Name = c.Name,
        Description = c.Description,
        RequiresPrescription = c.RequiresPrescription
    };
}