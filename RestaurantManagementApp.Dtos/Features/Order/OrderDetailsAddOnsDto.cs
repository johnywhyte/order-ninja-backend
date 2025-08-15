namespace RestaurantManagementApp.Dtos.Features.Order;

public class OrderDetailsAddOnsDto
{
    public Guid Id { get; set; }
    public string AddOnName { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}