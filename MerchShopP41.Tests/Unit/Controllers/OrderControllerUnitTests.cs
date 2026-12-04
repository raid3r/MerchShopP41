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
    }

    [Fact]
    public async Task CreateOrder_AnswerOk()
    {
        var orderServiceMock = new Mock<IOrderService>();
        orderServiceMock.Setup(service => service.CreateOrderAsync())
            .ReturnsAsync(new Order { Id = 1 });

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: Mock.Of<IMapper>(),
            addOrderItemValidator: Mock.Of<FluentValidation.IValidator<AddOrderItemDto>>(),
            subOrderItemValidator: Mock.Of<FluentValidation.IValidator<SubOrderItemDto>>()
        );

        var result = await controller.CreateOrder();

        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);

        //  Location: api/Orders/1

        Assert.Equal(nameof(OrdersController.GetOrder), createdAtActionResult.ActionName); // 201
        Assert.Equal(1, createdAtActionResult.RouteValues["id"]);
        Assert.Equal(1, createdAtActionResult.Value);   
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
        var orderServiceMock = new Mock<IOrderService>();
        orderServiceMock.Setup(service => service.GetOrderByIdAsync(It.Is<int>(id => id == 1)))
            .ReturnsAsync((Order?)null);

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: Mock.Of<IMapper>(),
            addOrderItemValidator: Mock.Of<FluentValidation.IValidator<AddOrderItemDto>>(),
            subOrderItemValidator: Mock.Of<FluentValidation.IValidator<SubOrderItemDto>>()
        );
        var result = await controller.GetOrder(1);
        Assert.IsType<NotFoundResult>(result.Result);
    }



    [Fact]
    public async Task GetOrder_ReturnsOk_WhenOrderExists()
    {
        var orderServiceMock = new Mock<IOrderService>();
        var order = new Order { Id = 1 };
        // декілька налаштувань моків для різних методів сервісу
        orderServiceMock.Setup(service => service.GetOrderByIdAsync(1))
            .ReturnsAsync(order);
        orderServiceMock.Setup(service => service.CreateOrderAsync())
            .ReturnsAsync(order);


        var mapperMock = new Mock<IMapper>();
        mapperMock.Setup(m => m.Map<OrderDto>(order))
            .Returns(new OrderDto { Id = 1 });

        var controller = new OrdersController(
            orderService: orderServiceMock.Object,
            mapper: mapperMock.Object,
            addOrderItemValidator: Mock.Of<FluentValidation.IValidator<AddOrderItemDto>>(),
            subOrderItemValidator: Mock.Of<FluentValidation.IValidator<SubOrderItemDto>>()
        );
        var result = await controller.GetOrder(1);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrderDto = Assert.IsType<OrderDto>(okResult.Value);
        Assert.Equal(1, returnedOrderDto.Id);
    }

}

/*


    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await orderService.GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound(); // 404 Not Found
        }
        return Ok(mapper.Map<OrderDto>(order)); // 200 OK with OrderDto
    }
 * 
 */