using FluentValidation;
using MerchShopP41.Models.DTO;

namespace MerchShopP41.Models.Validation;

public class AddOrderItemValidator: AbstractValidator<AddOrderItemDto>
{
    public AddOrderItemValidator(MerchApiDb dbContext)
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId must be greater than 0.")
            .CustomAsync(async (productId, context, cancellationToken) =>
            {
                var product = await dbContext.Products.FindAsync(new object[] { productId }, cancellationToken);
                if (product == null || !product.IsAvailable)
                {
                    context.AddFailure("ProductId", "Product does not exist or is not available.");
                }
            });

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}

public class SubOrderItemValidator : AbstractValidator<SubOrderItemDto>
{
    public SubOrderItemValidator(MerchApiDb dbContext)
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId must be greater than 0.")
            .CustomAsync(async (productId, context, cancellationToken) =>
            {
                var product = await dbContext.Products.FindAsync(new object[] { productId }, cancellationToken);
                if (product == null || !product.IsAvailable)
                {
                    context.AddFailure("ProductId", "Product does not exist or is not available.");
                }
            });

        RuleFor(x => x.Quantity)
            .LessThan(0).WithMessage("Quantity must be less than 0.");
    }
}