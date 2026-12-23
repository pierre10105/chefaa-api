using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Enums;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync();
    Task<ServiceResult<SupplierDto>> CreateAsync(SupplierSaveDto dto);
    Task<ServiceResult<SupplierDto>> UpdateAsync(int id, SupplierSaveDto dto);
    Task<ServiceResult<bool>> DeleteAsync(int id);
    Task<List<SupplierSalesDto>> GetTopAsync(int take);
}

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;

    public SupplierService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SupplierDto>> GetAllAsync()
    {
        return await _db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SupplierDto
            {
                SupplierId = s.SupplierId,
                Name = s.Name,
                Country = s.Country,
                ProductCount = s.Products.Count
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<SupplierDto>> CreateAsync(SupplierSaveDto dto)
    {
        var name = dto.Name.Trim();
        if (await NameTakenAsync(name, null))
            return ServiceResult<SupplierDto>.Fail($"A supplier named \"{name}\" already exists.", 409);

        var supplier = new Supplier
        {
            Name = name,
            Country = CleanCountry(dto.Country)
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();
        return ServiceResult<SupplierDto>.Ok(ToDto(supplier, 0));
    }

    public async Task<ServiceResult<SupplierDto>> UpdateAsync(int id, SupplierSaveDto dto)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier == null)
            return ServiceResult<SupplierDto>.Fail("Supplier not found.", 404);

        var name = dto.Name.Trim();
        if (await NameTakenAsync(name, id))
            return ServiceResult<SupplierDto>.Fail($"A supplier named \"{name}\" already exists.", 409);

        supplier.Name = name;
        supplier.Country = CleanCountry(dto.Country);

        await _db.SaveChangesAsync();

        var productCount = await _db.Products.CountAsync(p => p.SupplierId == id);
        return ServiceResult<SupplierDto>.Ok(ToDto(supplier, productCount));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier == null)
            return ServiceResult<bool>.Fail("Supplier not found.", 404);

        if (await _db.Products.AnyAsync(p => p.SupplierId == id))
            return ServiceResult<bool>.Fail(
                "This supplier still has products. Assign them to another supplier first.", 409);

        _db.Suppliers.Remove(supplier);
        await _db.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<List<SupplierSalesDto>> GetTopAsync(int take)
    {
        take = Math.Clamp(take, 1, 20);

        // Only items from orders that weren't cancelled count as sales
        var sales = _db.OrderItems
            .Where(i => i.Order!.Status != OrderStatus.Cancelled && i.Product!.SupplierId != null)
            .GroupBy(i => i.Product!.SupplierId)
            .Select(g => new
            {
                SupplierId = g.Key,
                UnitsSold = g.Sum(i => i.Quantity),
                Revenue = g.Sum(i => i.Quantity * i.UnitPrice)
            });

        // Left join so suppliers without sales still show up with 0
        var query =
            from s in _db.Suppliers.AsNoTracking()
            join x in sales on (int?)s.SupplierId equals x.SupplierId into sx
            from x in sx.DefaultIfEmpty()
            select new SupplierSalesDto
            {
                SupplierId = s.SupplierId,
                Name = s.Name,
                ProductCount = s.Products.Count,
                UnitsSold = (int?)x!.UnitsSold ?? 0,
                Revenue = (decimal?)x!.Revenue ?? 0m
            };

        return await query
            .OrderByDescending(s => s.UnitsSold)
            .ThenByDescending(s => s.Revenue)
            .ThenBy(s => s.Name)
            .Take(take)
            .ToListAsync();
    }

    // Case-insensitive, so "Multipharma" and "multipharma" can't both exist
    private Task<bool> NameTakenAsync(string name, int? exceptId)
    {
        var lowered = name.ToLower();
        return _db.Suppliers.AnyAsync(s =>
            s.Name.ToLower() == lowered &&
            (exceptId == null || s.SupplierId != exceptId));
    }

    private static string? CleanCountry(string? country) =>
        string.IsNullOrWhiteSpace(country) ? null : country.Trim();

    private static SupplierDto ToDto(Supplier s, int productCount) => new()
    {
        SupplierId = s.SupplierId,
        Name = s.Name,
        Country = s.Country,
        ProductCount = productCount
    };
}
