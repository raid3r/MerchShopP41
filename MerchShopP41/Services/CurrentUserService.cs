using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace MerchShopP41.Services;

public interface ICurrentUserService
{
    string? GetCurrentUserId();
}

public class CurrentUserService(IHttpContextAccessor? httpContextAccessor) : ICurrentUserService
{
    public string? GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return string.IsNullOrWhiteSpace(userIdClaim) ? null : userIdClaim;
    }
}
