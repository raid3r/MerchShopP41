using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore.InMemory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace MerchShopP41.Tests.Integration;

public class MerchShopFactory : WebApplicationFactory<Program>
{
    // Унікальна назва бази даних для кожного тесту
    private readonly string _dbName = "merchshop_test_" + Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        

        builder.ConfigureServices(services =>
        {
            // Тут можна додати налаштування для тестового середовища, якщо потрібно

            // Видаляємо існуючі налаштування бази даних, щоб використовувати тестову базу даних
            services.RemoveAll<Microsoft.EntityFrameworkCore.DbContextOptions<MerchShopP41.Models.MerchApiDb>>();
            services.RemoveAll<IDbContextOptionsConfiguration<MerchShopP41.Models.MerchApiDb>>();
            // Видаляємо існуючий контекст бази даних, щоб використовувати тестову базу даних
            //services.RemoveAll<MerchShopP41.Models.MerchApiDb>();

            // Додаємо тестову базу даних InMemory
            services.AddDbContext<MerchShopP41.Models.MerchApiDb>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });
            // Можна додати інші сервіси або налаштування для тестів тут

        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MerchShopP41.Models.MerchApiDb>();
            // InMemory-провайдер не підтримує міграції, тому створюємо схему (разом із HasData) через EnsureCreated
            db.Database.EnsureCreated();
        }

        return host;
    }


}
