using ECommerceAPI.Features.Customer.GetAllCustomers.Dtos;

namespace ECommerceAPI.Features.Customer.GetCustomerById.Dtos
{
    public class CutomerByIdResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public ICollection<OrderRelatedToCustomerByIdResponseDto> Orders { get; set; }
    }
}
