namespace RestaurantManagementApp.Extension.Mapping.Customer;

public static class CustomerMapper
{
    public static UserDto ToDto(this TblUser user)
    {
        return new UserDto
        {
            UserId = user.Id,
            UserName = user.Name,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    public static TblCustomer ToEntity(this CreateCustomerDto customerDto)
    {
        var userId = Guid.NewGuid();
        return new TblCustomer
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            User = new TblUser
            {
                Id = userId,
                Name = customerDto.UserName,
                Email = customerDto.Email,
                PhoneNumber = customerDto.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            }
        };
    }
    
    public static TblCustomer ToEntity(this UpdateCustomerDto customerDto, TblCustomer customer)
    {
        customer.User.Name = customerDto.UserName ?? customer.User.Name;
        customer.User.Email = customerDto.Email ?? customer.User.Email;
        customer.User.PhoneNumber = customerDto.PhoneNumber ?? customer.User.PhoneNumber;
        customer.User.UpdatedAt = DateTime.UtcNow;
        return customer;
    }
    
    public static CustomerDto ToDto(this TblCustomer customer)
    {
        return new CustomerDto
        {
            CustomerId = customer.Id,
            UserId = customer.UserId,
            User = new UserDto
            {
                UserId = customer.UserId,
                UserName = customer.User.Name,
                Email = customer.User.Email,
                PhoneNumber = customer.User.PhoneNumber,
                CreatedAt = customer.User.CreatedAt,
                UpdatedAt = customer.User.UpdatedAt
            }
        };
    }

    public static TblCustomer ToEntity(this CustomerDto customerDto)
    {
        return new TblCustomer
        {
            Id = customerDto.CustomerId,
            UserId = customerDto.UserId,
            User = new TblUser
            {
                Id = customerDto.User.UserId,
                Name = customerDto.User.UserName,
                Email = customerDto.User.Email,
                PhoneNumber = customerDto.User.PhoneNumber,
                CreatedAt = customerDto.User.CreatedAt,
                UpdatedAt = customerDto.User.UpdatedAt
            }
        };
    }
}