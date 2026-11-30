using AutoMapper;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MerchShopP41.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMapper mapper, MerchApiDb dbContext): ControllerBase
{
    // GET /api/products — список ProductDto (Id, Name, Price), лише товари з IsAvailable = true
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {
        var products = await dbContext.Products
            .Where(p => p.IsAvailable)
            .AsNoTracking() // Використовуємо AsNoTracking для оптимізації запиту, оскільки ми не будемо змінювати ці об'єкти
            .ToListAsync();

        var productDtos = mapper.Map<List<ProductDto>>(products);
        return Ok(productDtos);
    }



    // GET /api/products/{id} — один товар або 404 (немає або не активний)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsAvailable);

        if (product == null)
        {
            return NotFound();
        }

        var productDto = mapper.Map<ProductDto>(product);
        return Ok(productDto);
    }
}
