namespace MerchShopP41.Models;

public class OrderItem
{
    //OrderItem: Id, OrderId, ProductId, Quantity, UnitPrice(ціна, зафіксована в момент додавання)
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } // Навігаційна властивість до Order
    public int ProductId { get; set; }
    public Product Product { get; set; } // Навігаційна властивість до Product
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
