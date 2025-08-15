namespace RestaurantManagementApp.Modules.Features.Customer;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Result<List<CustomerDto>>> GetAllCustomers()
    {
        Result<List<CustomerDto>> result;
        try
        {
            var customers = _context.TblCustomers
                .Include(u => u.User)
                .ToListAsync();
            if (customers == null || !customers.Result.Any())
            {
                result = Result<List<CustomerDto>>.Failure("No customers found.");
                return result;
            }
            result = Result<List<CustomerDto>>.Success(customers.Result.Select(c => c.ToDto()).ToList());
        }
        catch (Exception e)
        {
            result = Result<List<CustomerDto>>.Failure(e.Message);
        }

        return result;
    }

    public async Task<Result<CustomerDto>> GetCustomerById(Guid customerId)
    {
        Result<CustomerDto> result;
        try
        {
            var customer = await GetSpecificCustomer(c => c.Id == customerId);
            if (customer == null)
            {
                result = Result<CustomerDto>.Failure("Customer not found.");
                return result;
            }
            result = Result<CustomerDto>.Success(customer.ToDto());
        }
        catch (Exception e)
        {
            result = Result<CustomerDto>.Failure(e.Message);
        }

        return result;
    }

    public async Task<Result<CustomerDto>> CreateCustomer(CreateCustomerDto customerDto)
    {
        Result<CustomerDto> result;
        try
        {
            if(string.IsNullOrWhiteSpace(customerDto.UserName))
            {
                return Result<CustomerDto>.Failure("Username is required.");
            }
            if (await IsCustomerDuplicate(c => c.User.Name == customerDto.UserName))
            {
                return Result<CustomerDto>.Failure("Username already exists.");
            }
            var customer = await _context.TblCustomers.AddAsync(customerDto.ToEntity());
            _context.SaveChanges();

            result = Result<CustomerDto>.Success(customer.Entity.ToDto());
        }
        catch (Exception e)
        {
            result = Result<CustomerDto>.Failure(e.Message);
        }

        return result;
    }

    public async Task<Result<CustomerDto>> UpdateCustomer(Guid customerId, UpdateCustomerDto updateCustomerDto)
    {
        Result<CustomerDto> result;
        try
        {
            if(customerId == Guid.Empty || updateCustomerDto == null)
            {
                return Result<CustomerDto>.Failure("Invalid customer ID or update data.");
            }
            var customer = await _context.TblCustomers
                .Include(u => u.User)
                .FirstOrDefaultAsync(c => c.Id == customerId);
            if (customer == null)
            {
                return Result<CustomerDto>.Failure("Customer not found.");
            }
            var updatedCustomer = _context.Update(updateCustomerDto.ToEntity(customer));
            await _context.SaveChangesAsync();
            result = Result<CustomerDto>.Success(updatedCustomer.Entity.ToDto());
        }
        catch (Exception e)
        {
            result = Result<CustomerDto>.Failure(e.Message);
        }

        return result;
    }

    public async Task<Result<CustomerDto>> DeleteCustomer(Guid customerId)
    {
        Result<CustomerDto> result;
        try
        {
            var customer = await GetSpecificCustomer(c => c.Id == customerId);
            if (customer == null)
            {
                result = Result<CustomerDto>.Failure("Customer not found.");
                return result;
            }
            _context.TblCustomers.Remove(customer);
            _context.SaveChanges();
            result = Result<CustomerDto>.DeleteSuccess(customer.ToDto());
        }
        catch (Exception e)
        {
            result = Result<CustomerDto>.Failure(e.Message);
        }

        return result;
    }
    
    private async Task<bool> IsCustomerDuplicate(
        Expression<Func<TblCustomer, bool>> expression
    )
    {
        return await _context.TblCustomers.AnyAsync(
            expression
        );
    }

    private async Task<TblCustomer?> GetSpecificCustomer(
        Expression<Func<TblCustomer, bool>> expression
    )
    {
        return await _context.TblCustomers
            .Include(u => u.User)
            .FirstOrDefaultAsync(
            expression
        );
    }
}