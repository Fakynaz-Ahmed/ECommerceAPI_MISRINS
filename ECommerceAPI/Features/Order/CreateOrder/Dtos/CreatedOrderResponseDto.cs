namespace ECommerceAPI.Features.Order.CreateOrder.Dtos
{
    public class CreatedOrderResponseDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
