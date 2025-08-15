namespace RestaurantManagementApp.Dtos.Features.Email;

public class ConfirmEmailDto
{
    public string Name { get; set; }
    public string Date { get; set; }
    public string Time { get; set; }
    public string Email { get; set; }
    public string NumberOfPeople { get; set; }
    public string PhoneNumber { get; set; }
    public string TableNumber { get; set; }
}