namespace MerchShopP41.Models.DTO;

public class OrderDto
{
    public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);

}
