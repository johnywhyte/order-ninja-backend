namespace RestaurantManagementApp.Modules.Features.Reservation;

public interface IReservationService
{
    Task<Result<IEnumerable<ReservationDto>>> GetReservationsAsync();
    Task<Result<ReservationDto>> GetReservationByIdAsync(Guid reservationId);
    Task<Result<ReservationDto>> CreateReservationAsync(CreateReservationDto reservationDto);
    Task<Result<ReservationDto>> UpdateReservationAsync(Guid reservationId, UpdateReservationDto updateReservationDto);
    Task<Result<ReservationDto>> UpdateReservationStatusAsync(Guid reservationId, bool status);
    Task<Result<ReservationDto>> UpdateReservationTableAsync(Guid reservationId, Guid tableId);
    Task<Result<ReservationDto>> UpdateReservationBookingSlotAsync(Guid reservationId, Guid bookingSlotId);
    Task<Result<ReservationDto>> DeleteReservationAsync(Guid reservationId);
    Task<Result<IEnumerable<ReservationDto>>> GetReservationsWithQueryValuesAsync(string? reservationNumber, DateOnly? date);



}