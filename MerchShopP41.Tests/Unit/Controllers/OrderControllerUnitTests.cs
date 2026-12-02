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

public class OrderControllerUnitTests
{
    /*
     * 1 рівень OrdersController - тестуємо
     * 2 рівень  IOrderService      +      IMapper +    IValidator<AddOrderItemDto> + IValidator<SubOrderItemDto> - мокуються
     * 3 рівень         IRepository<Order> - не мокуються, бо не використовуються безпосередньо в контролері
     * 4 рівень         DbContext - не мокуються, бо не використовуються безпосередньо в контролері  
     *  
     */

    [Fact]
    public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var orderServiceMock = new Mock<IOrderService>();
        orderServiceMock.Setup(service => service.AddOrderItem(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
          .Returns(Task.CompletedTask);

        var addOrderItemValidatorMock = new Mock<FluentValidation.IValidator<AddOrderItemDto>>();
        addOrderItemValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<AddOrderItemDto>(), default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: Mock.Of<IMapper>(),
            addOrderItemValidator: addOrderItemValidatorMock.Object,
            subOrderItemValidator: Mock.Of<FluentValidation.IValidator<SubOrderItemDto>>()
        );

        var addOrderItemDto = new AddOrderItemDto
        {
            ProductId = 1,
            Quantity = 1
        };

        var result = await controller.AddOrderItem(1, addOrderItemDto);

        Assert.IsType<NoContentResult>(result);


        //var productServiceMock = new Mock<IProductService>();
        //productServiceMock.Setup(service => service.GetProductAsync(It.IsAny<int>()))
        //    .ReturnsAsync((Product?)null);

        //var mapperMock = new Mock<IMapper>();


        //var controller = new ProductsController(
        //    productService: productServiceMock.Object,
        //    mapper: mapperMock.Object
        //    ); 


        //var result = await controller.GetProduct(999); // Використовуємо неіснуючий ID

        //Assert.IsType<NotFoundResult>(result.Result); //404 Not Found

    }
}

/*
 [HttpPost("{id:int}/items/add")]
    public async Task<IActionResult> AddOrderItem(int id, [FromBody] AddOrderItemDto addOrderItemDto)
    {
        var validationResult = await addOrderItemValidator.ValidateAsync(addOrderItemDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors); // 400 Bad Request
        }

        try
        {
            await orderService.AddOrderItem(id, addOrderItemDto.ProductId, addOrderItemDto.Quantity);
            return NoContent(); // 204 No Content

        } catch (ArgumentNullException ex)
        {
            validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("OrderId", ex.Message));
            return NotFound(validationResult.Errors); // 404 Not Found
        }
        catch (InvalidOperationException ex)
        {
            validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("OrderStatus", ex.Message));
            return Conflict(validationResult.Errors); // 409 Conflict
        }
        catch (Exception ex)
        {
            validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("ServerError", ex.Message));
            return StatusCode(500, validationResult.Errors); // 500 Internal Server Error
        }
    }
 * 
 */