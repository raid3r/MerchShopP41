namespace MerchShopP41.Models.ForTest;

public class GreettigService(ISystemClock systemClock)
{
    private string GetGreetingByHour(int currentHour)
    {
        var morning = "Добрий ранок";
        var afternoon = "Добрий день";
        var evening = "Добрий вечір";
        var night = "Доброї ночі";

        return currentHour switch
        {
            >= 6 and < 12 => morning,
            >= 12 and < 18 => afternoon,
            >= 18 and < 22 => evening,
            _ => night
        };
    }

    public string GetGreeting()
    {
        //return "Доброї ночі";
        return GetGreetingByHour(systemClock.GetCurrentDateTime.Hour);
    }

}
