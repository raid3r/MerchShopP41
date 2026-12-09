namespace MerchShopP41.Models.DTO;

public class ProfileDto
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string DisplayName { get; set; }

    public List<string> Roles { get;set; } = new List<string>();
}
