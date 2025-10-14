using ECommerceAPI.Domain.Entities;

namespace ECommerceAPI.Features.Order.CreateOrder.Dtos
{
    public class CreateOrderRequestDto
    {
        public int CustomerId { get; set; }
        public List<int> ProductIds { get; set; } = new List<int>();
    }
}
