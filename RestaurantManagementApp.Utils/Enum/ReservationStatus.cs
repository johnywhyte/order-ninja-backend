namespace RestaurantManagementApp.Utils.Enum;

public class ReservationStatus : SmartEnum<ReservationStatus>
{
    public static readonly ReservationStatus Confirmed = new ReservationStatus("Confirmed", 1);
    public static readonly ReservationStatus Cancelled = new ReservationStatus("Cancelled", 2);
    public ReservationStatus(string name, int value) : base(name, value)
    {
    }
}