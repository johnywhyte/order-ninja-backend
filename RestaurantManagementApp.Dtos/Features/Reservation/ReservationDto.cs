namespace RestaurantManagementApp.Dtos.Features.Reservation;

public class ReservationDto
{
    public Guid Id { get; set; }
    public string ReservationNumber { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int NumberOfPeople { get; set; }
    public int PhoneNumber { get; set; }
    public string Email { get; set; }
    public string SpecialRequest { get; set; }
    public bool IsConfirm { get; set; }
    public Guid? BookingSlotId { get; set; }
    public DateOnly? ReservationDate { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public Guid? TableId { get; set; }
    public string? TableNumber { get; set; }
}