using ECommerceAPI.Domain.Enums;

namespace ECommerceAPI.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public double TotalPrice { get; set; }
        public int CustomerId { get; set; } 
        public Customer Customer { get; set; }
        public ICollection<Product> OrderItems { get; set; } = new List<Product>();

        public void CalculateTotalPrice() => TotalPrice = OrderItems.Sum(p => p.Price);

    }
}
