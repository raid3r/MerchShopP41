namespace MerchShopP41.Models.ForTest;

public class SystemClock : ISystemClock
{
    public DateTime GetCurrentDateTime => DateTime.Now;
}
