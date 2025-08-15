namespace RestaurantManagementApp.Dtos.Features.Reservation;

public class UpdateReservationDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int NumberOfPeople { get; set; }
    public int PhoneNumber { get; set; }
    public string Email { get; set; }
    public string SpecialRequest { get; set; }
}