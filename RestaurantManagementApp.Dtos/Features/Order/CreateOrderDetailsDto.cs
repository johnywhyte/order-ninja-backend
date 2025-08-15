namespace RestaurantManagementApp.Dtos.Features.Order;

public class CreateOrderDetailsDto
{
    public Guid MenuItemId { get; set; }
    public int Quantity { get; set; }
    public List<CreateOrderDetailsAddOnsDto>? AddOns { get; set; }
}