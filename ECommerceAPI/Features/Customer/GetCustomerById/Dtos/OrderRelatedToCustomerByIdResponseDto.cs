using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Enums;

namespace ECommerceAPI.Features.Customer.GetCustomerById.Dtos
{
    public class OrderRelatedToCustomerByIdResponseDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = string.Empty;
        public double TotalPrice { get; set; }
        public ICollection<ProductToOrderToCustomerByIdResponseDto> OrderItems { get; set; } = new List<ProductToOrderToCustomerByIdResponseDto>();
    }
}
