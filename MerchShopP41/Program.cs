using Microsoft.EntityFrameworkCore;
using MerchShopP41.Models;
using MerchShopP41.Services;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MerchShopP41.Models.Options;
using Microsoft.Extensions.Options;


// builder -> services -> своя фабрика  -> app -> middleware -> endpoints -> своя фабрика -> run

var builder = WebApplication.CreateBuilder(args);

/*
 Створити TokenOptions
заповлючати його з конфігурації
використовувати IOptions<TokenOptions> в TokenService

  
 */
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations() // Перевірка наявності обов'язкових полів та правильності форматів
    .ValidateOnStart(); // Перевірка конфігурації під час запуску програми


builder.Services.AddOptions<ShopInfoOptions>()
    .Bind(builder.Configuration.GetSection("ShopInfo")) // Прив'язка конфігурації до класу ShopInfoOptions
    .ValidateDataAnnotations() // Перевірка наявності обов'язкових полів та правильності форматів
    .ValidateOnStart(); // Перевірка конфігурації під час запуску програми

// Додати сервіс для роботи з базою даних
builder.Services.AddDbContext<MerchApiDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor(); // Додати доступ до HttpContext

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services
    .AddIdentityCore<AppUser>(options =>
    {
        // Налаштування вимог до пароля
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 4;
        options.Password.RequiredUniqueChars = 0;

        options.User.RequireUniqueEmail = true; // Вимога унікальної електронної пошти

        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // Час блокування після невдалих спроб входу
        options.Lockout.MaxFailedAccessAttempts = 5; // Максимальна кількість невдалих спроб входу

        options.SignIn.RequireConfirmedEmail = false; // Вимога підтвердження електронної пошти при вході
        options.SignIn.RequireConfirmedPhoneNumber = false; // Вимога підтвердження номера телефону при вході

    })
    .AddRoles<IdentityRole>() // Додати підтримку ролей
    .AddEntityFrameworkStores<MerchApiDb>() // Використовувати базу даних для зберігання користувачів та ролей
    .AddSignInManager(); // Додати менеджер входу

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, opt) =>
    {
        var jwt = opt.Value;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey))
        };

    });

    //.AddJwtBearer(options =>
    //{


//    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidIssuer = builder.Configuration["Jwt:Issuer"],

//        ValidateAudience = true,
//        ValidAudience = builder.Configuration["Jwt:Audience"],

//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,

//        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey))
//    };
//});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("BackDoorPolicy", policy =>
    {
        policy.RequireAssertion(context =>
        {
            var httpContext = context.Resource as Microsoft.AspNetCore.Http.HttpContext;


            if (httpContext == null)
            {
                return false;
            }

            var backDoorHeader = httpContext.Request.Headers["X-BackDoor"].FirstOrDefault();
            var backDoorKey = builder.Configuration["BackDoor:Key"];

            if (backDoorHeader == backDoorKey)
            {
                return true;
            }

            return false;
        });
    });



});



// Сервіс дял роботи з контролерами
builder.Services.AddControllers();

// Додати AutoMapper
builder.Services.AddAutoMapper(o => { }, typeof(Program));

// Додати FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();


// Додати сервіси
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.UseAuthentication(); // Додати аутентифікацію
app.UseAuthorization(); // Додати авторизацію

// Додати контролери (роутинг)
app.MapControllers();
app.UseDefaultFiles(); // Дозволяє обслуговувати index.html за замовчуванням
app.UseStaticFiles(); // Дозволяє обслуговувати статичні файли з wwwroot


// Створення ролей Admin та User, якщо вони ще не існують (при запуску програми)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    var roles = new[] {
        UserRoles.Admin,
        UserRoles.User,
    };

    foreach (var role in roles)
    {
        var roleExists = await roleManager.RoleExistsAsync(role);
        if (!roleExists)
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}



app.Run();




/*

Завдання: «Мерч-крамниця»

Робимо Web API для маленького інтернет-магазину мерчу: футболки, худі, наліпки, килимки для миші.

Бекенд пишемо РУКАМИ, без ШІ. Фронтенд на чистому JS можна згенерувати через ШІ.


+Microsoft.EntityFrameworkCore.Sqlite
+Microsoft.EntityFrameworkCore.Design
+Microsoft.EntityFrameworkCore.Tools
+AutoMapper
+FluentValidation
+FluentValidation.DependencyInjectionExtensions

Через контролери, через DI, через EF Core, через FluentValidation, через AutoMapper.

Частина 1 — Каталог

GET /api/products — список ProductDto (Id, Name, Price), лише товари з IsAvailable = true
GET /api/products/{id} — один товар або 404 (немає або не активний)

Промт для генерації фронтенду (JS + HTML + CSS) для цих двох ендпоінтів:

тут
C:\Users\kvvkv\source\repos\MerchShopP41\MerchShopP41\wwwroot\index.html

зроби щось схоже на магазин мерча, продукти з бекенжду, чистий об'єктний JS, без фреймворків, 
дизайн як у магазина 
«Мерч-крамниця»
Робимо Web API для маленького інтернет-магазину мерчу: футболки, худі, наліпки, килимки для миші.

---

abstract class OrderStatus
{
    public const string Cart = "Cart";
    public const string Placed = "Placed";
}


Моделі (EF Core)

Product: Id, Name, Price, IsAvailable
Order: Id, Status (Cart / Placed), CreatedAt, PlacedAt (може бути null), List<OrderItem> Items
OrderItem: Id, OrderId, ProductId, Quantity, UnitPrice (ціна, зафіксована в момент додавання)

Кошик — це просто замовлення зі статусом Cart.
Додайте 5–6 товарів через seed-дані.


Частина 2 — Кошик

POST /api/orders — створює порожній кошик, повертає 201 і його id
GET /api/orders/{id} — перегляд кошика (OrderDto): позиції з назвою, кількістю, ціною та сумою рядка + загальна сума
POST /api/orders/{id}/items — тіло { "productId": 3, "quantity": 2 }. Якщо товар уже є в кошику, збільшити кількість
DELETE /api/orders/{id}/items/{productId} — прибрати позицію з кошика

+OrderDto
+OrderItemDto
+OrderMapping
+AddOrderItemDto
+OrderValidator


Рівень 3 — Оформлення

POST /api/orders/{id}/checkout — статус стає Placed, записується PlacedAt
Порожній кошик оформити не можна: 400
Після оформлення будь-яке додавання чи видалення повертає 409 Conflict із зрозумілим повідомленням

Додати можливість не тільки додавати кількість а й зменшувати



Створити тести для контролерів ProductsController та OrdersController, 
використовуючи InMemory базу даних.




ASP.NET Identity

 - тіло запита 
    {"key": "XXXXX"}
 - строка запиту 
    ?key="XXXXX"
 - по кукісам
       Cookie: .AspNetCore.Identity.Application=XXXXX
 - по токену 
       Authorization: Bearer XXXXX
 - по токену (JWT)
       Authorization: Bearer XXXXX
 
- зовнішній провайдер (Google, Facebook, GitHub)

+ рольовий доступ (адмін, користувач)
+ 2-факторна аутентифікація (SMS, Google Authenticator)

JWT - Json Web Token — це стандарт відкритого формату (RFC 7519) для передачі даних між сторонами у вигляді JSON-об'єкта. 
Цей об'єкт може бути підписаний цифровим підписом (наприклад, за допомогою HMAC або RSA) для забезпечення цілісності та автентичності даних.

pwsh -c "[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))"

dotnet user-secrets init --project MerchShopP41
dotnet user-secrets set "Jwt:Key" "вставити згенерований ключ сюди" --project MerchShopP41



eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJmYmYyNDIxMS02M2ZiLTRkODEtOTM2My0xYmZlNzQ3YjhjMWEiLCJlbWFpbCI6InRlc3QxQGV4YW1wbGUuY29tIiwiZGlzcGxheV9uYW1lIjoiVGVzdCBVc2VyIDEiLCJqdGkiOiI3NjNjYTZjNi0yY2E1LTQ5NWEtYTMxOS02MDYxN2YzNDZhMjgiLCJuYmYiOjE3OTY4Mzc1MTIsImV4cCI6MTc5Njg0MTExMiwiaWF0IjoxNzk2ODM3NTEyLCJpc3MiOiJNZXJjaFNob3BQNDEiLCJhdWQiOiJtZXJjaHNob3BwNDEuY29tIn0.0m5s4nYbefEteoCbg6lpX7WsP4pVRSnHq50qBEL46Z0


 HMACSHA256(
   base64UrlEncode(header) + "." +
   base64UrlEncode(payload),
   secret)



header
{
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9
{"alg":"HS256","typ":"JWT"}
.
payload
{
eyJzdWIiOiJmYmYyNDIxMS02M2ZiLTRkODEtOTM2My0xYmZlNzQ3YjhjMWEiLCJlbWFpbCI6InRlc3QxQGV4YW1wbGUuY29tIiwiZGlzcGxheV9uYW1lIjoiVGVzdCBVc2VyIDEiLCJqdGkiOiI3NjNjYTZjNi0yY2E1LTQ5NWEtYTMxOS02MDYxN2YzNDZhMjgiLCJuYmYiOjE3OTY4Mzc1MTIsImV4cCI6MTc5Njg0MTExMiwiaWF0IjoxNzk2ODM3NTEyLCJpc3MiOiJNZXJjaFNob3BQNDEiLCJhdWQiOiJtZXJjaHNob3BwNDEuY29tIn0
.
signature
0m5s4nYbefEteoCbg6lpX7WsP4pVRSnHq50qBEL46Z0


*/