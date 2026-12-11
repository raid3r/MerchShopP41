using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using MerchShopP41.Models.Validation;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Services;

public class OrderService(MerchApiDb dbContext, ICurrentUserService currentUserService) : IOrderService
{
    public async Task<Order> CreateOrderAsync()
    {
        var order = new Order();
        order.UserId = currentUserService.GetCurrentUserId() ?? throw new InvalidOperationException("No authenticated user found.");
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        var currentUserId = currentUserService.GetCurrentUserId() ?? throw new InvalidOperationException("No authenticated user found.");
        return await dbContext.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == currentUserId) // Ensure the order belongs to the current user
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    

    public async Task AddOrderItem(int orderId, int productId, int quantity)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null)
        {
            throw new ArgumentNullException("Order not found.");
        }
        if (order.Status == OrderStatus.Placed)
        {
            throw new InvalidOperationException("Cannot modify a placed order");
        }
        
        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (existingOrderItem != null)
        {
            existingOrderItem.Quantity += quantity;
        }
        else
        {
            var product = await dbContext.Products.FindAsync(productId);

            var newOrderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product!.Id,
                Quantity = quantity,
                UnitPrice = product.Price
            };
            order.Items.Add(newOrderItem);
        }
        await dbContext.SaveChangesAsync();
        return;
    }

}
