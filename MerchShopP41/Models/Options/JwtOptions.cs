using System.ComponentModel.DataAnnotations;

namespace MerchShopP41.Models.Options;

public class JwtOptions
{
    [Required(ErrorMessage = "JWT Key is required.")]
    [MinLength(32, ErrorMessage = "JWT Key must be at least 32 characters")]
    public string Key { get; set; } = null!;
    [Required(ErrorMessage = "JWT Issuer is required.")]
    public string Issuer { get; set; } = null!;
    [Required(ErrorMessage = "JWT Audience is required.")]
    public string Audience { get; set; } = null!;
    [Required(ErrorMessage = "JWT Expiration time is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Expiration time must be a positive integer.")]
    public int ExpiresInMinutes { get; set; }
}
