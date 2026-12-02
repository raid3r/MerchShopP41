using MerchShopP41.Models.ForTest;
using Moq;

namespace MerchShopP41.Tests;

class TestSystemClock : ISystemClock
{
    private readonly DateTime _fixedDateTime;
    public TestSystemClock(DateTime fixedDateTime)
    {
        _fixedDateTime = fixedDateTime;
    }
    public DateTime GetCurrentDateTime => _fixedDateTime;
}


public class TestsForSystemClock
{
    [Fact]
    public void GetCurrentDateTime_ReturnsCurrentDateTime()
    {
        var clock = new SystemClock();
        var realTime = DateTime.Now;
        var currentDateTime = clock.GetCurrentDateTime;

        Assert.True((currentDateTime - realTime).TotalSeconds < 1);

    }
}


public class GreetingServiceUnitTest
{
    [Fact]
    public void GetGreeting_ReturnsCorrectGreeting()
    {
        var expectations = new List<(DateTime dateTime, string expectedGreeting)>
        {
            (new DateTime(2024, 1, 1, 6, 0, 0), "Добрий ранок"),
            (new DateTime(2024, 1, 1, 11, 0, 0), "Добрий ранок"),
            (new DateTime(2024, 1, 1, 12, 0, 0), "Добрий день"),
            (new DateTime(2024, 1, 1, 17, 0, 0), "Добрий день"),
            (new DateTime(2024, 1, 1, 18, 0, 0), "Добрий вечір"),
            (new DateTime(2024, 1, 1, 21, 0, 0), "Добрий вечір"),
            (new DateTime(2024, 1, 1, 4, 0, 0), "Доброї ночі"),
            (new DateTime(2024, 1, 1, 5, 0, 0), "Доброї ночі")
        };

        foreach (var (dateTime, expectedGreeting) in expectations)
        {
            var clock = new TestSystemClock(dateTime);
            var greetingService = new GreettigService(clock);
            var actualGreeting = greetingService.GetGreeting();
            Assert.Equal(expectedGreeting, actualGreeting);
        }
    }

    /*
     *  GreettigService                    - OK
     *       ISystemClock SystemClock      - OK
     * 
     */


    [Fact]
    public void GetGreeting_ReturnsCorrectGreetingUseMoq()
    {
        var expectations = new List<(DateTime dateTime, string expectedGreeting)>
        {
            (new DateTime(2024, 1, 1, 6, 0, 0), "Добрий ранок"),
            (new DateTime(2024, 1, 1, 11, 0, 0), "Добрий ранок"),
            (new DateTime(2024, 1, 1, 12, 0, 0), "Добрий день"),
            (new DateTime(2024, 1, 1, 17, 0, 0), "Добрий день"),
            (new DateTime(2024, 1, 1, 18, 0, 0), "Добрий вечір"),
            (new DateTime(2024, 1, 1, 21, 0, 0), "Добрий вечір"),
            (new DateTime(2024, 1, 1, 4, 0, 0), "Доброї ночі"),
            (new DateTime(2024, 1, 1, 5, 0, 0), "Доброї ночі")
        };

        foreach (var (dateTime, expectedGreeting) in expectations)
        {
            // Створюємо мок (заміщення) для ISystemClock 
            var clock = new Mock<ISystemClock>();

            // Створюємо мок для ISystemClock і налаштовуємо його,
            // щоб він повертав потрібну дату та час
            clock
                .Setup(c => c.GetCurrentDateTime) // Налаштовуємо метод GetCurrentDateTime
                .Returns(dateTime); // Повертаємо потрібну дату та час

            var greetingService = new GreettigService(clock.Object);
            var actualGreeting = greetingService.GetGreeting();
            Assert.Equal(expectedGreeting, actualGreeting);
        }
    }
}
