using FluentValidation;

namespace ECommerceAPI.Features.Order.CreateOrder
{
    
    public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderValidator()
        {
            RuleFor(o => o.customerId)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Customer ID is required and greater than 0.");

            RuleFor(o => o.ProductIds)
                .NotNull().WithMessage("Products list cannot be null.")
                .Must(p => p != null && p.Any())
                .WithMessage("Order must contain at least one product.");
        }
    }
}
