using MerchShopP41.Models;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Services;

public interface IProductService
{
    public Task<List<Product>> GetProductsAsync();

    public Task<Product?> GetProductAsync(int id);

}
