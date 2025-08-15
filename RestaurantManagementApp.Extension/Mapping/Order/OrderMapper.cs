using RestaurantManagementApp.Extension.Mapping.Table;

namespace RestaurantManagementApp.Extension.Mapping.Order;

public static class OrderMapper
{
    public static TblOrder ToEntity(this OrderDto datamodel)
    {
        return new TblOrder
        {
            Id = datamodel.Id,
            CustomerId = datamodel.CustomerId,
            TableId = datamodel.TableId,
            OrderDate = datamodel.OrderDate,
            OrderStatus = datamodel.OrderStatus,
            OrderDetails = datamodel.OrderDetails.Select(x => x.ToEntity()).ToList()
        };
    }

    // public static TblOrder ToEntity(this UpdateOrderDto datamodel)
    // {
    //     return new TblOrder
    //     {
    //         Id = datamodel.OrderId,
    //         OrderDate = datamodel.OrderDate,
    //         TotalAmount = datamodel.TotalAmount,
    //         OrderDetails = datamodel.OrderItems.Select(x => x.ToEntity()).ToList()
    //     };
    // }

    public static OrderDto ToDto(this TblOrder entity)
    {
        return new OrderDto
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            TableId = entity.TableId,
            OrderDate = entity.OrderDate,
            TotalAmount = entity.TotalAmount,
            OrderStatus = entity.OrderStatus,
            OrderDetails = entity.OrderDetails.Select(x => x.ToDto()).ToList()
        };
    }
}