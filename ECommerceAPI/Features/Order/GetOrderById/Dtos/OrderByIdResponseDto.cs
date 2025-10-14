namespace ECommerceAPI.Features.Order.GetOrderById.Dtos
{
    public class OrderByIdResponseDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int numberOfProducts { get; set; }

    }
}
