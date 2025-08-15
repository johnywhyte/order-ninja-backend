using RestaurantManagementApp.Dtos.Features.Table;

namespace RestaurantManagementApp.Dtos.Features.Order;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid? CustomerId { get; set; }
    public CustomerDto Customer { get; set; }
    public Guid TableId { get; set; }
    public TableDto Table { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; }
    public List<OrderDetailsDto> OrderDetails { get; set; }
}