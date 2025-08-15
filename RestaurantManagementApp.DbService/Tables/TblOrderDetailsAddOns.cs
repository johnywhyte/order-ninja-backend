namespace RestaurantManagementApp.DbService.Tables;

public class TblOrderDetailsAddOns
{
    public Guid Id { get; set; }
    public string AddOnName { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}