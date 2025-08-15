namespace RestaurantManagementApp.Extension.Mapping.Order;

public static class OrderDetailsMapper
{
    public static TblOrderDetails ToEntity(this OrderDetailsDto datamodel)
    {
        return new TblOrderDetails
        {
            Id = datamodel.Id,
            OrderId = datamodel.OrderId,
            MenuItemId = datamodel.MenuItemId,
            AddOns = datamodel.AddOns != null
                ? datamodel.AddOns.Select(x => x.ToEntity()).ToList()
                : null,
            UnitPrice = datamodel.UnitPrice,
            SubTotal = datamodel.SubTotal,
            Quantity = datamodel.Quantity
        };
    }

    public static OrderDetailsDto ToDto(this TblOrderDetails entity)
    {
        return new OrderDetailsDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            MenuItemId = entity.MenuItemId,
            MenuItem = entity.MenuItem.ToDto(),
            AddOns = entity.AddOns != null
                ? entity.AddOns.Select(x => x.ToDto()).ToList()
                : null,
            UnitPrice = entity.UnitPrice,
            SubTotal = entity.SubTotal,
            Quantity = entity.Quantity
        };
    }

    public static TblOrderDetailsAddOns ToEntity(this OrderDetailsAddOnsDto datamodel)
    {
        return new TblOrderDetailsAddOns
        {
            Id = datamodel.Id,
            AddOnName = datamodel.AddOnName,
            SubTotal = datamodel.SubTotal,
            Quantity = datamodel.Quantity
        };
    }
    
    public static OrderDetailsAddOnsDto ToDto(this TblOrderDetailsAddOns entity)
    {
        return new OrderDetailsAddOnsDto
        {
            Id = entity.Id,
            AddOnName = entity.AddOnName,
            SubTotal = entity.SubTotal,
            Quantity = entity.Quantity
        };
    }

    public static OrderDetailsAddOnsDto ToDto(this TblCustomizeOption datamodel, int quantity)
    {
        return new OrderDetailsAddOnsDto
        {
            Id = Guid.NewGuid(),
            AddOnName = datamodel.Name,
            SubTotal = datamodel.Price * quantity,
            Quantity = quantity
        };
    }
}