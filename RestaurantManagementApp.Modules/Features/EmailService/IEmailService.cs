namespace RestaurantManagementApp.Modules.Helper.Email;

public interface IEmailService
{
    Task<Result<string>> SendEmailAsync(ReservationDto reservation);
}