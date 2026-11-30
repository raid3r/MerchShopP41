using Microsoft.AspNetCore.Mvc;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
namespace MerchShopP41.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    MerchApiDb dbContext,
    IMapper mapper,
    IValidator<AddOrderItemDto> addOrderItemValidator,
    IValidator<SubOrderItemDto> subOrderItemValidator
    ) : ControllerBase
{

    [HttpPost]
    public async Task<ActionResult<int>> CreateOrder()
    {
        var order = new Order();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order.Id);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await GetOrderByIdAsync(id);

        if (order == null)
        {
            return NotFound();
        }
        return Ok(mapper.Map<OrderDto>(order));
    }

    private async Task<Order> GetOrderByIdAsync(int id)
    {
        var order = await dbContext.Orders
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order;
    }


    [HttpDelete("{id:int}/items/{productId:int}")]
    public async Task<IActionResult> RemoveOrderItem(int id, int productId)
    {
        var order = await GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound("Order not found."); // 404 Not Found
        }
        var orderItem = order.Items.FirstOrDefault(oi => oi.ProductId == productId);
        if (orderItem == null)
        {
            return NotFound("Order item not found."); // 404 Not Found
        }
        if (order.Status == OrderStatus.Placed)
        {
            return Conflict("Cannot modify a placed order."); // 409 Conflict
        }

        dbContext.OrderItems.Remove(orderItem);
        await dbContext.SaveChangesAsync();
        return NoContent(); // 204 No Content
    }


    [HttpPost("{id:int}/items/subtract")]
    public async Task<IActionResult> SubtractOrderItem(int id, [FromBody] SubOrderItemDto subOrderItemDto)
    {
        var order = await GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound("Order not found."); // 404 Not Found
        }
        if (order.Status == OrderStatus.Placed)
        {
            return Conflict("Cannot modify a placed order."); // 409 Conflict
        }
        var validationResult = await subOrderItemValidator.ValidateAsync(subOrderItemDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors); // 400 Bad Request
        }
        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == subOrderItemDto.ProductId);
        if (existingOrderItem == null)
        {
            return NotFound("Order item not found."); // 404 Not Found
        }
        existingOrderItem.Quantity += subOrderItemDto.Quantity;
        if (existingOrderItem.Quantity <= 0)
        {
            dbContext.OrderItems.Remove(existingOrderItem);
        }
        await dbContext.SaveChangesAsync();
        return NoContent(); // 204 No Content
    }


    [HttpPost("{id:int}/items/add")]
    public async Task<IActionResult> AddOrderItem(int id, [FromBody] AddOrderItemDto addOrderItemDto)
    {
        var order = await GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound("Order not found."); // 404 Not Found
        }
        if (order.Status == OrderStatus.Placed)
        {
            return Conflict("Cannot modify a placed order."); // 409 Conflict
        }
        var validationResult = await addOrderItemValidator.ValidateAsync(addOrderItemDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors); // 400 Bad Request
        }
        var existingOrderItem = order.Items.FirstOrDefault(oi => oi.ProductId == addOrderItemDto.ProductId);
        if (existingOrderItem != null)
        {
            existingOrderItem.Quantity += addOrderItemDto.Quantity;
        }
        else
        {
            var product = await dbContext.Products.FindAsync(addOrderItemDto.ProductId);
            
            var newOrderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product!.Id,
                Quantity = addOrderItemDto.Quantity,
                UnitPrice = product.Price
            };
            order.Items.Add(newOrderItem);
        }
        await dbContext.SaveChangesAsync();
        return NoContent(); // 204 No Content
    }


    // POST /api/orders/{id}/checkout — статус стає Placed, записується PlacedAt
    // Порожній кошик оформити не можна: 400
    // Після оформлення будь-яке додавання чи видалення повертає 409 Conflict із зрозумілим повідомленням

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> CheckoutOrder(int id)
    {
        var order = await GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound("Order not found."); // 404 Not Found
        }
        if (order.Items.Count == 0)
        {
            return BadRequest("Cannot checkout an empty cart."); // 400 Bad Request
        }
        if (order.Status == OrderStatus.Placed)
        {
            return Conflict("Order has already been placed."); // 409 Conflict
        }

        order.Status = OrderStatus.Placed;
        order.PlacedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
        return NoContent(); // 204 No Content
    }



}
