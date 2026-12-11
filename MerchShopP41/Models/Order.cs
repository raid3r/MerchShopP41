using System.ComponentModel.DataAnnotations.Schema;

namespace MerchShopP41.Models;

abstract public class OrderStatus
{
    public const string Cart = "Cart";
    public const string Placed = "Placed";
}

public class Order
{
    public int Id { get; set; }
    public string Status { get; set; } = OrderStatus.Cart; // "Cart" або "Placed"
    public DateTime CreatedAt { get; set; }
    public DateTime? PlacedAt { get; set; } // Може бути null, якщо ще не оформлено
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    [ForeignKey("User")]
    public string UserId { get; set; } // Зовнішній ключ до користувача

    public virtual AppUser User { get; set; } // Навігаційна властивість до користувача

}
