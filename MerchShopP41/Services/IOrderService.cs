using MerchShopP41.Models;

namespace MerchShopP41.Services;

public interface IOrderService
{
    public Task<Order> CreateOrderAsync();
    public Task<Order?> GetOrderByIdAsync(int id);
    public Task AddOrderItem(int orderId, int productId, int quantity);
}
