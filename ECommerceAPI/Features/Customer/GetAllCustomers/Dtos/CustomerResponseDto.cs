using ECommerceAPI.Domain.Entities;

namespace ECommerceAPI.Features.Customer.GetAllCustomers.Dtos
{
    public class CustomerResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public ICollection<OrderRelatedToCustomerResponseDto> Orders { get; set; } = new List<OrderRelatedToCustomerResponseDto>();
    }
}
