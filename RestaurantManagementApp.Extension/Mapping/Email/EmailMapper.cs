namespace RestaurantManagementApp.Extension.Mapping.Email;

public static class EmailMapper
{
    public static ConfirmEmailDto ToEmailDto(this ReservationDto reservation)
    {
        return new ConfirmEmailDto
        {
            Name = reservation.FirstName,
            Date = reservation.ReservationDate.ToString(),
            Time = $"{reservation.StartTime:hh\\:mm} - {reservation.EndTime:hh\\:mm}",
            Email = reservation.Email,
            NumberOfPeople = reservation.NumberOfPeople.ToString(),
            PhoneNumber = reservation.PhoneNumber.ToString(),
            TableNumber = reservation.TableNumber
        };
    }
}