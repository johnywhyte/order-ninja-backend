namespace RestaurantManagementApp.Extension.Mapping.Reservation;

public static class ReservationMapper
{
    public static ReservationDto ToDto(this TblReservation reservation)
    {
        return new ReservationDto
        {
            Id = reservation.Id,
            ReservationNumber = reservation.ReservationNumber,
            NumberOfPeople = reservation.NumberOfPeople,
            FirstName = reservation.FirstName,
            LastName = reservation.LastName,
            PhoneNumber = reservation.PhoneNumber,
            Email = reservation.Email,
            SpecialRequest = reservation.SpecialRequest,
            IsConfirm = reservation.IsConfirm,
            BookingSlotId = reservation.BookingSlotId,
            ReservationDate = reservation.BookingSlot?.BookingDate ?? null,
            StartTime = reservation.BookingSlot?.StartTime ?? null,
            EndTime = reservation.BookingSlot?.EndTime ?? null,
            TableId = reservation?.TableId ?? null,
            TableNumber = reservation.Table?.TableNumber ?? null,
        };
    }

    public static TblReservation ToEntity(this CreateReservationDto dto)
    {
        return new TblReservation
        {
            Id = Guid.NewGuid(),
            ReservationNumber = Converter.ReservationNumberGenerator(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            NumberOfPeople = dto.NumberOfPeople,
            SpecialRequest = dto.SpecialRequest,
            IsConfirm = true,
            BookingSlotId = dto.BookingSlotId,
            TableId = dto.TableId
        };
    }

    public static TblReservation ToEntity(this UpdateReservationDto dto, TblReservation reservation)
    {
        reservation.FirstName = dto.FirstName;
        reservation.LastName = dto.LastName;
        reservation.PhoneNumber = dto.PhoneNumber;
        reservation.Email = dto.Email;
        reservation.NumberOfPeople = dto.NumberOfPeople;
        reservation.SpecialRequest = dto.SpecialRequest;
        return reservation;
    }
}