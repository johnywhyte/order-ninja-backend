namespace RestaurantManagementApp.Dtos.Features.Cart;

public class UpdateCartItemDto
{
    public Guid CartItemId { get; set; }
    public Guid MenuItemId { get; set; }
    public int Quantity { get; set; }
}