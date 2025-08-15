namespace RestaurantManagementApp.Extension;

public static class Extension
{
    public static CategoryDto ToDto(this TblCategory dataModel)
    {
        return new CategoryDto
        {
            CategoryId = dataModel.CategoryId,
            CategoryName = dataModel.CategoryName
        };
    }

    public static TblCategory ToEntity(this CategoryDto categoryDto)
    {
        return new TblCategory
        {
            CategoryId = categoryDto.CategoryId,
            CategoryName = categoryDto.CategoryName
        };
    }

    public static TblCategory ToEntity(this CreateCategoryDto categoryDto)
    {
        return new TblCategory
        {
            CategoryName = categoryDto.CategoryName
        };
    }

    public static MenuItemDto ToDto(this TblMenuItem dataModel)
    {
        return new MenuItemDto
        {
            MenuItemId = dataModel.MenuItemId,
            MenuItemName = dataModel.MenuItemName,
            Description = dataModel.Description,
            Price = dataModel.Price,
            CategoryId = dataModel.CategoryId,
            Category = dataModel.Category?.ToDto(),
            ImageUrl = dataModel.ImageUrl,
            CustomizeOptions = dataModel.MenuItemCustomizeOptions == null
                ? null
                : dataModel.MenuItemCustomizeOptions.Select(x => x.CustomizeOption.ToDto()).ToList()
        };
    }

    public static MenuItemDto ToDto(this CreateMenuItemDto menuItemDto)
    {
        return new MenuItemDto
        {
            MenuItemName = menuItemDto.MenuItemName,
            Description = menuItemDto.Description,
            Price = menuItemDto.Price,
            ImageUrl = string.IsNullOrEmpty(menuItemDto.ImageUrl) ? "" : menuItemDto.ImageUrl,
        };
    }

    public static TblMenuItem ToEntity(this CreateMenuItemDto menuItemDto)
    {
        return new TblMenuItem
        {
            MenuItemName = menuItemDto.MenuItemName,
            Description = menuItemDto.Description,
            Price = menuItemDto.Price,
            ImageUrl = menuItemDto.ImageUrl
        };
    }

    public static TblCustomizeOption ToEntity(this CreateCustomizeOptionDto customizeOptionDto)
    {
        return new TblCustomizeOption
        {
            Name = customizeOptionDto.CustomizeOptionName,
            Price = customizeOptionDto.Price
        };
    }

    public static TblCustomizeOption ToEntity(this UpdateCustomizeOptionDto customizeOptionDto, TblCustomizeOption option)
    {
        option.Name = customizeOptionDto.Name != null
            ? customizeOptionDto.Name
            : option.Name;
        option.Price = customizeOptionDto.Price != null
            ? customizeOptionDto.Price.Value
            : option.Price;

        return option;
    }

    public static TblCustomizeOption ToEntity(this CustomizeOptionDto customizeOptionDto)
    {
        return new TblCustomizeOption
        {
            CustomizeOptionId = customizeOptionDto.CustomizeOptionId,
            Name = customizeOptionDto.CustomizeOptionName,
            Price = customizeOptionDto.Price
        };
    }

    public static CustomizeOptionDto ToDto(this TblCustomizeOption customizeOption)
    {
        return new CustomizeOptionDto
        {
            CustomizeOptionId = customizeOption.CustomizeOptionId,
            CustomizeOptionName = customizeOption.Name,
            Price = customizeOption.Price
        };
    }

    public static MenuItemCustomizeOptionDto ToDto(this TblMenuItemCustomizeOption menuItemCustomizeOption)
    {
        return new MenuItemCustomizeOptionDto
        {
            MenuItemId = menuItemCustomizeOption.MenuItemId,
            CustomizeOptionId = menuItemCustomizeOption.CustomizeOptionId
        };
    }

    

    public static AdminDto ToDto(this TblAdmin admin)
    {
        return new AdminDto
        {
            AdminId = admin.Id,
            Password = admin.HashedPassword,
            UserId = admin.UserId,
            User = new UserDto
            {
                UserId = admin.UserId,
                UserName = admin.User.Name,
                Email = admin.User.Email,
                PhoneNumber = admin.User.PhoneNumber,
                CreatedAt = admin.User.CreatedAt,
                UpdatedAt = admin.User.UpdatedAt
            }
        };
    }

    public static TblAdmin ToEntity(this AdminDto adminDto)
    {
        return new TblAdmin
        {
            Id = adminDto.AdminId,
            HashedPassword = adminDto.Password,
            UserId = adminDto.UserId,
            User = new TblUser
            {
                Id = adminDto.User.UserId,
                Name = adminDto.User.UserName,
                Email = adminDto.User.Email,
                PhoneNumber = adminDto.User.PhoneNumber,
                CreatedAt = adminDto.User.CreatedAt,
                UpdatedAt = adminDto.User.UpdatedAt
            }
        };
    }

    public static CartItemDto ToDto(this TblCartItem cartItem)
    {
        return new CartItemDto
        {
            CartItemId = cartItem.Id,
            CartId = cartItem.CartId,
            MenuItemId = cartItem.MenuItemId,
            Quantity = cartItem.Quantity,
        };
    }

    public static TblCartItem ToEntity(this CreateCartItemDto cartItemDto)
    {
        return new TblCartItem
        {
            CartId = new Guid(),
            MenuItemId = cartItemDto.MenuItemId,
            Quantity = cartItemDto.Quantity
        };
    }

    // public static CartItemDto ToDto(this CreateCartItemDto cartItemDto, Guid cartItemId)
    // {
    //     return new CartItemDto
    //     {
    //         CartItemId = cartItemId,
    //         CartId = cartItemDto.CartId,
    //         MenuItemId = cartItemDto.MenuItemId,
    //         Quantity = cartItemDto.Quantity
    //     };
    // }
    public static CartDto ToDto(this TblCart cart)
    {
        var result =  new CartDto
        {
            CartId = cart.Id,
            CustomerId = cart.CustomerId,
            Customer = cart.Customer?.ToDto(),
            Total = cart.Total,
            CartItems = cart.CartItems == null
                ? null
                : cart.CartItems.Select(x => x.ToDto()).ToList()
        };
        return result;
    }

    public static TblCart ToEntity(this CreateCartDto cartDto)
    {
        return new TblCart
        {
            Id = Guid.NewGuid(),
            CustomerId = cartDto.CustomerId,
            Total = 0
        };
    }

    public static CartDto ToDto(this CreateCartDto cartDto)
    {
        return new CartDto
        {
            CustomerId = cartDto.CustomerId,
        };
    }
}