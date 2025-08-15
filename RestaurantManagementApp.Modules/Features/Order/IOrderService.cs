namespace RestaurantManagementApp.Modules.Features.Order;

public interface IOrderService
{
    Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto);
    Task<Result<OrderDto>> GetOrderByIdAsync(Guid orderId);
    Task<Result<IEnumerable<OrderDto>>> GetAllOrdersAsync();
    Task<Result<OrderDto>> UpdateOrderStatusAsync(Guid orderId, string orderStatus);
    Task<Result<OrderDto>> DeleteOrderAsync(Guid orderId);
    Task<Result<List<OrderDetailsDto>>> GetOrderDetailsByOrderIdAsync(Guid orderId);
}