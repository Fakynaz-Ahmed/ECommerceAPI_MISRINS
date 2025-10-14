namespace ECommerceAPI.Features.Customer.CreateCustomer.Dtos
{
    public class CreatedCustomerResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
