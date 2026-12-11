using Microsoft.AspNetCore.Mvc;
using MerchShopP41.Models.DTO;
using Microsoft.Extensions.Options;
using MerchShopP41.Models.Options;

namespace MerchShopP41.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopController(IOptions<ShopInfoOptions> shopInfoOptions) : ControllerBase
{

    [HttpGet("info")]
    public async Task<IActionResult> GetInfo()
    {
        var shopInfo = shopInfoOptions.Value;

        return Ok(new ShopInfoDto
        {
            Name = shopInfo.Name,
            Description = shopInfo.Description,
            ContactEmail = shopInfo.ContactEmail,
            ContactPhone = shopInfo.ContactPhone,
            Address = shopInfo.Address,
            ExchangeRate = shopInfo.ExchangeRate
        });

    }

}
