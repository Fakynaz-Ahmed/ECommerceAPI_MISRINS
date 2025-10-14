namespace ECommerceAPI.Features.Customer.CreateCustomer.Dtos
{
    public class CreateCustomerRequestDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
