namespace ECommerceAPI.Features.Customer.GetAllCustomers.Dtos
{
    public class OrderRelatedToCustomerResponseDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set; }
    }
}
