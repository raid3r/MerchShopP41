using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using MerchShopP41.Controllers;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using MerchShopP41.Services;

namespace MerchShopP41.Tests.Unit.Controllers;

public class ProductControllerUnitTests
{

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var productServiceMock = new Mock<IProductService>();
        productServiceMock.Setup(service => service.GetProductAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        var mapperMock = new Mock<IMapper>();


        var controller = new ProductsController(
            productService: productServiceMock.Object,
            mapper: mapperMock.Object
            ); 


        var result = await controller.GetProduct(999); // Використовуємо неіснуючий ID

        Assert.IsType<NotFoundResult>(result.Result); //404 Not Found

    }

    [Fact]
    public async Task GetProduct_ReturnsOkAndProductDto_WhenProductExists()
    {
        // Замінник  сервісу IProductService
        var productServiceMock = new Mock<IProductService>();
        // Замінник  сервісу IMapper
        var mapperMock = new Mock<IMapper>();
        // Створюємо тестовий продукт та відповідний DTO
        var product = new Product { Id = 1, Name = "Test Product", Price = 10.0m, IsAvailable = true };
        var productDto = new ProductDto { Id = 1, Name = "Test Product", Price = 10.0m };


        productServiceMock.Setup(service => service.GetProductAsync(It.IsAny<int>()))
            .ReturnsAsync(product);

        mapperMock.Setup(m => m.Map<ProductDto>(It.IsAny<Product>()))
            .Returns(productDto);

        var controller = new ProductsController(
            productService: productServiceMock.Object,
            mapper: mapperMock.Object
        );

        var result = await controller.GetProduct(1);

        // Перевіряємо, що результат є OkObjectResult і містить правильний ProductDto
        var okResult = Assert.IsType<OkObjectResult>(result.Result); // 200 OK
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        // Перевіряємо, що повернутий DTO відповідає очікуваному
        Assert.Equal(1, returnedProduct.Id);
        Assert.Equal(productDto.Name, returnedProduct.Name);
        Assert.Equal(productDto.Price, returnedProduct.Price);
    }

    /*
     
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

      
     */


}
