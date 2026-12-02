using AutoMapper;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Services;

public class ProductService(MerchApiDb dbContext) : IProductService
{

    public async Task<List<Product>> GetProductsAsync()
    {
        return await dbContext.Products
            .Where(p => p.IsAvailable)
            .AsNoTracking() // Використовуємо AsNoTracking для оптимізації запиту, оскільки ми не будемо змінювати ці об'єкти
            .ToListAsync();
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        return await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsAvailable);

    }
}
