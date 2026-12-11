using System.ComponentModel.DataAnnotations;

namespace MerchShopP41.Models.Options;

public class ShopInfoOptions
{
    [Required(ErrorMessage = "Shop name is required.")]
    [MinLength(3, ErrorMessage = "Shop name must be at least 3 characters long.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Shop description is required.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters long.")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Contact email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string ContactEmail { get; set; }

    [Required(ErrorMessage = "Contact phone is required.")]
    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string ContactPhone { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; }

    [Required(ErrorMessage = "Exchange rate is required.")]
    [Range(40.00, double.MaxValue, ErrorMessage = "Exchange rate must be a positive number.")]
    public decimal ExchangeRate { get; set; }
}
