using ChefaaApi.Models;

namespace ChefaaApi.Data;

public static class SeedData
{
    public static readonly Supplier[] Suppliers =
    {
        new() { SupplierId = 1, Name = "Ibnsina Pharma",                          Country = "Egypt" },
        new() { SupplierId = 2, Name = "United Company of Pharmacists",           Country = "Egypt" },
        new() { SupplierId = 3, Name = "Pharma Overseas",                         Country = "Egypt" },
        new() { SupplierId = 4, Name = "Multipharma",                             Country = "Egypt" },
        new() { SupplierId = 5, Name = "Egyptian Pharmaceutical Trading Company", Country = "Egypt" },
    };

    public static readonly Category[] Categories =
    {
        new() { CategoryId = 1, Name = "Pain Relief", Description = "Painkillers and fever reducers", RequiresPrescription = false },
        new() { CategoryId = 2, Name = "Vitamins & Supplements", Description = "Daily vitamins and minerals", RequiresPrescription = false },
        new() { CategoryId = 3, Name = "Antibiotics", Description = "Prescription-only antibiotics", RequiresPrescription = true },
        new() { CategoryId = 4, Name = "Skin Care", Description = "Moisturizers, ointments and sun protection", RequiresPrescription = false },
    };

    public static readonly Product[] Products =
    {
        new() { ProductId = 1,  CategoryId = 1, SupplierId = 1, Name = "Panadol 500mg",           ActiveIngredient = "Paracetamol",                  Price = 25m,  StockQuantity = 100, ImageUrl = "https://placehold.co/300x300?text=Panadol" },
        new() { ProductId = 2,  CategoryId = 1, SupplierId = 2, Name = "Brufen 400mg",            ActiveIngredient = "Ibuprofen",                    Price = 38.5m, StockQuantity = 80,  ImageUrl = "https://placehold.co/300x300?text=Brufen" },
        new() { ProductId = 3,  CategoryId = 1, SupplierId = 3, Name = "Cataflam 50mg",           ActiveIngredient = "Diclofenac Potassium",         Price = 45m,  StockQuantity = 60,  ImageUrl = "https://placehold.co/300x300?text=Cataflam" },
        new() { ProductId = 4,  CategoryId = 1, SupplierId = 3, Name = "Voltaren Emulgel",        ActiveIngredient = "Diclofenac Diethylamine",      Price = 85m,  StockQuantity = 40,  ImageUrl = "https://placehold.co/300x300?text=Voltaren" },

        new() { ProductId = 5,  CategoryId = 2, SupplierId = 4, Name = "Centrum Adults",          ActiveIngredient = "Multivitamin",                 Price = 220m, StockQuantity = 50,  ImageUrl = "https://placehold.co/300x300?text=Centrum" },
        new() { ProductId = 6,  CategoryId = 2, SupplierId = 1, Name = "Vitamin C 1000mg",        ActiveIngredient = "Ascorbic Acid",                Price = 60m,  StockQuantity = 120, ImageUrl = "https://placehold.co/300x300?text=Vitamin+C" },
        new() { ProductId = 7,  CategoryId = 2, SupplierId = 5, Name = "Vitamin D3 5000 IU",      ActiveIngredient = "Cholecalciferol",              Price = 95m,  StockQuantity = 70,  ImageUrl = "https://placehold.co/300x300?text=Vitamin+D3" },
        new() { ProductId = 8,  CategoryId = 2, SupplierId = 4, Name = "Omega-3 Fish Oil",        ActiveIngredient = "Fish Oil",                     Price = 180m, StockQuantity = 45,  ImageUrl = "https://placehold.co/300x300?text=Omega-3" },
        new() { ProductId = 9,  CategoryId = 2, SupplierId = 5, Name = "Zinc 50mg",               ActiveIngredient = "Zinc Sulfate",                 Price = 70m,  StockQuantity = 90,  ImageUrl = "https://placehold.co/300x300?text=Zinc" },

        new() { ProductId = 10, CategoryId = 3, SupplierId = 2, Name = "Augmentin 1g",            ActiveIngredient = "Amoxicillin / Clavulanic Acid", Price = 150m, StockQuantity = 30, ImageUrl = "https://placehold.co/300x300?text=Augmentin" },
        new() { ProductId = 11, CategoryId = 3, SupplierId = 1, Name = "Zithromax 500mg",         ActiveIngredient = "Azithromycin",                 Price = 130m, StockQuantity = 25,  ImageUrl = "https://placehold.co/300x300?text=Zithromax" },
        new() { ProductId = 12, CategoryId = 3, SupplierId = 5, Name = "Ciprofloxacin 500mg",     ActiveIngredient = "Ciprofloxacin",                Price = 90m,  StockQuantity = 35,  ImageUrl = "https://placehold.co/300x300?text=Ciprofloxacin" },
        new() { ProductId = 13, CategoryId = 3, SupplierId = 3, Name = "Flagyl 500mg",            ActiveIngredient = "Metronidazole",                Price = 40m,  StockQuantity = 55,  ImageUrl = "https://placehold.co/300x300?text=Flagyl" },

        new() { ProductId = 14, CategoryId = 4, SupplierId = 4, Name = "Cetaphil Moisturizing Cream", ActiveIngredient = "Glycerin",                Price = 250m, StockQuantity = 40,  ImageUrl = "https://placehold.co/300x300?text=Cetaphil" },
        new() { ProductId = 15, CategoryId = 4, SupplierId = 2, Name = "Bepanthen Ointment",      ActiveIngredient = "Dexpanthenol",                 Price = 75m,  StockQuantity = 65,  ImageUrl = "https://placehold.co/300x300?text=Bepanthen" },
        new() { ProductId = 16, CategoryId = 4, SupplierId = 1, Name = "Sunscreen SPF 50",        ActiveIngredient = "Zinc Oxide",                   Price = 320m, StockQuantity = 0,   ImageUrl = "https://placehold.co/300x300?text=Sunscreen" },
    };
}