namespace RestaurantManagementApp.Dtos.Features.BookingSlot;

public class UpdateBookingSlotStatusDto
{
    public Guid BookingSlotId { get; set; }
    public string BookingStatus { get; set; }
}