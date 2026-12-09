using AutoMapper;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using MerchShopP41.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMapper mapper,IProductService productService): ControllerBase
{
    // GET /api/products — список ProductDto (Id, Name, Price), лише товари з IsAvailable = true
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {
        var products = await productService.GetProductsAsync();

        var productDtos = mapper.Map<List<ProductDto>>(products);
        return Ok(productDtos);
    }



    // GET /api/products/{id} — один товар або 404 (немає або не активний)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await productService.GetProductAsync(id);

        if (product == null)
        {
            return NotFound(); // 404
        }

        var productDto = mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }
}

/*
 * Розробити тест для метода контроллера  ProductsController GetProducts
 * 
 * Розробити тести для усіх методів OrdersController
 * 
 * 
 * ---
 * 
 
Додати авторизацію через ASP.NET Identity + Microsoft.AspNetCore.Identity.EntityFrameworkCore

Стоврити контроллер з методами для реєстрації та входу

Зробити контролле для роботи с замовленнями лише для авторизованих корсувачів
Продемонструвати роботу

 * 
 */ 