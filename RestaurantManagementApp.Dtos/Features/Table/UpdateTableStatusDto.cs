namespace RestaurantManagementApp.Dtos.Features.Table;

public class UpdateTableStatusDto
{
    public Guid TableId { get; set; }
    public string TableStatus { get; set; }
}