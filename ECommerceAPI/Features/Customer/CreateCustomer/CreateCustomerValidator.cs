using FluentValidation;

namespace ECommerceAPI.Features.Customer.CreateCustomer
{
   
    public class CreateCustomerValidator: AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerValidator()
        {
            RuleFor(c => c.fullName)
                .NotEmpty().WithMessage("Customer name is required.");

            RuleFor(c => c.email)
                .NotEmpty().WithMessage("Email is required.");
            RuleFor(c => c.email)
                .EmailAddress().WithMessage("Invalid email format.")
                .When(c => !string.IsNullOrWhiteSpace(c.email));

            RuleFor(c => c.phone)
                .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.")
                .When(c => !string.IsNullOrEmpty(c.phone));
        }
    }
}
