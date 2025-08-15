namespace RestaurantManagementApp.Modules.Features.Order;

public class OrderService : IOrderService
{
    private readonly AppDbContext _appDbContext;

    public OrderService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        Result<OrderDto> result;
        try
        {
            var calculatedOrder = await CreateOrderDtoWithTotalAmount(createOrderDto);
            
            var newOrder = await _appDbContext.TblOrders.AddAsync(calculatedOrder.ToEntity());
            await _appDbContext.SaveChangesAsync();

            result = Result<OrderDto>.SaveSuccess(newOrder.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<OrderDto>.Failure(ex);
        }

        return result;
    }
    
    public async Task<Result<OrderDto>> GetOrderByIdAsync(Guid orderId)
    {
        Result<OrderDto> result;
        try
        {
            var order = await GetSpecificOrder(
                x => x.Id == orderId
            );
            if (order is null)
            {
                result = Result<OrderDto>.NotFound("Order Not Found.");
                return result;
            }

            result = Result<OrderDto>.Success(order.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<OrderDto>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<IEnumerable<OrderDto>>> GetAllOrdersAsync()
    {
        Result<IEnumerable<OrderDto>> result;
        try
        {
            var lst = await _appDbContext.TblOrders
                .Include(x => x.OrderDetails)
                    .ThenInclude(od => od.MenuItem)
                        .ThenInclude(mi => mi.Category)
                .Include(c => c.OrderDetails)
                    .ThenInclude(c => c.AddOns)
                .Include(x => x.Customer)
                    .ThenInclude(u => u.User)
                .Include(x => x.Table)
                .ToListAsync();
            result = Result<IEnumerable<OrderDto>>.Success(lst.Select(x => x.ToDto()));
        }
        catch (Exception ex)
        {
            result = Result<IEnumerable<OrderDto>>.Failure(ex);
        }

        return result;
    }

    public async Task<Result<OrderDto>> UpdateOrderStatusAsync(Guid orderId, string orderStatus)
    {
        Result<OrderDto> result;
        try
        {
            var status = OrderStatus.FromName(orderStatus, ignoreCase: true);
            var order = await GetSpecificOrder(x => x.Id == orderId);
            if (order is null)
            {
                result = Result<OrderDto>.NotFound("Order Not Found.");
                return result;
            }

            await UpdateTableStatus(status, order.TableId);
            
            order.OrderStatus = status.Name;
            var updatedOrder = _appDbContext.TblOrders.Update(order);
            await _appDbContext.SaveChangesAsync();
            result = Result<OrderDto>.UpdateSuccess(updatedOrder.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<OrderDto>.Failure(ex);
        }
        
        return result;
    }

    public async Task<Result<OrderDto>> DeleteOrderAsync(Guid orderId)
    {
        Result<OrderDto> result;
        try
        {
            var order = await GetSpecificOrder(
                x => x.Id == orderId
            );
            if (order is null)
            {
                result = Result<OrderDto>.NotFound("Order Not Found.");
                return result;
            }

            var removedOrder = _appDbContext.TblOrders.Remove(order);
            await _appDbContext.SaveChangesAsync();

            result = Result<OrderDto>.DeleteSuccess(removedOrder.Entity.ToDto());
        }
        catch (Exception ex)
        {
            result = Result<OrderDto>.Failure(ex);
        }

        return result;
    }


    public async Task<Result<List<OrderDetailsDto>>> GetOrderDetailsByOrderIdAsync(Guid orderId)
    {
        Result<List<OrderDetailsDto>> result;
        try
        {
            var order = await GetSpecificOrder(o => o.Id == orderId);
            if (order is null || order.OrderDetails is null || !order.OrderDetails.Any())
            {
                result = Result<List<OrderDetailsDto>>.NotFound("Order Details Not Found.");
                return result;
            }
            
            var orderDetails = order.OrderDetails.Select(od => od.ToDto()).ToList();
            result = Result<List<OrderDetailsDto>>.Success(orderDetails);

        }
        catch (Exception e)
        {
            result = Result<List<OrderDetailsDto>>.Failure(e);
        }

        return result;
    }

    
    private async Task UpdateTableStatus(OrderStatus status, Guid tableId)
    {
        if (status.Name == OrderStatus.Paid.Name)
        {
            var table = (await _appDbContext.TblTables
                .FirstOrDefaultAsync(x => x.Id == tableId))!;
            table.IsAvailable = TableStatus.Available.Name;
                
            _appDbContext.TblTables.Update(table);
        }
    }
    
    private async Task<bool?> IsOrderDuplicate(
        Expression<Func<TblOrder, bool>> expression
        )
    {
        return await _appDbContext.TblOrders.AnyAsync(
            expression
        );
    }

    private async Task<TblOrder?> GetSpecificOrder(
        Expression<Func<TblOrder, bool>> expression
    )
    {
        return await _appDbContext.TblOrders
            .Include(x => x.OrderDetails)
                .ThenInclude(od => od.MenuItem)
                    .ThenInclude(mi => mi.Category)
            .Include(c => c.OrderDetails)
                .ThenInclude(c => c.AddOns)
            .Include(x => x.Customer)
                .ThenInclude(u => u.User)
            .Include(x => x.Table)
            .FirstOrDefaultAsync(expression);
    }
    
    private async Task<OrderDto> CreateOrderDtoWithTotalAmount(CreateOrderDto createOrderDto)
    {
        var orderId = Guid.NewGuid();
        var order = new OrderDto()
        {
            Id = orderId,
            TableId = createOrderDto.TableId,
            CustomerId = createOrderDto.CustomerId,
            OrderDate = createOrderDto.OrderDate,
            OrderStatus = OrderStatus.Paid.Name,
            OrderDetails = await CalculatedOrderItems(createOrderDto, orderId)
        };
        decimal totalAmount = await CalculateOrder(order);
        order.TotalAmount = totalAmount;
        return order;
    }

    private async Task<List<OrderDetailsDto>> CalculatedOrderItems(CreateOrderDto order, Guid orderId)
    {
        var orderItems = new List<OrderDetailsDto>();
        foreach (var item in order.OrderItems)
        {
            var customizeOptions = await GetCustomizeOptions(item.AddOns);
            var addonstotal = customizeOptions.Sum(t => t.SubTotal);
            var menuItem = await _appDbContext.TblMenuItems
                .FirstOrDefaultAsync(x => x.MenuItemId == item.MenuItemId);
            var orderItem = new OrderDetailsDto
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                MenuItemId = item.MenuItemId,
                Quantity = item.Quantity,
                UnitPrice = menuItem?.Price ?? 0,
                SubTotal = await CalculateOrderItem(item.Quantity, menuItem.Price, addonstotal),
                AddOns = customizeOptions
            };
            orderItems.Add(orderItem);
        }

        return orderItems;
    }
    
    private async Task<List<OrderDetailsAddOnsDto>> GetCustomizeOptions(List<CreateOrderDetailsAddOnsDto> customizeOptionIds)
    {
        if (customizeOptionIds == null || !customizeOptionIds.Any())
        {
            return new List<OrderDetailsAddOnsDto>();
        }
        
        var lst = new List<OrderDetailsAddOnsDto>();
        foreach (var customizeOptionId in customizeOptionIds)
        {
            var customizeOption = await _appDbContext.TblCustomizeOptions
                .FirstOrDefaultAsync(x => x.CustomizeOptionId == customizeOptionId.CustomizeOptionId);
            if (customizeOption == null)
            {
                throw new Exception($"Customize option with ID {customizeOptionId.CustomizeOptionId} not found.");
            }
            lst.Add(customizeOption.ToDto(customizeOptionId.Quantity));
        }
        
        return lst;
    }

    private async Task<decimal> CalculateOrder(OrderDto orders)
    {
        return orders.OrderDetails.Sum(x => x.SubTotal);
    }

    private async Task<decimal> CalculateOrderItem(int quantity, decimal? unitPrice, decimal addonTotal)
    {
        return (decimal)(quantity * unitPrice) + addonTotal;
    }   
}