namespace RestaurantManagementApp.Modules.Features.Customer;

public interface ICustomerService
{
    Task<Result<List<CustomerDto>>> GetAllCustomers();
    Task<Result<CustomerDto>> GetCustomerById(Guid customerId);
    Task<Result<CustomerDto>> CreateCustomer(CreateCustomerDto customerDto);
    Task<Result<CustomerDto>> UpdateCustomer(Guid customerId, UpdateCustomerDto updateCustomerDto);
    Task<Result<CustomerDto>> DeleteCustomer(Guid customerId);
}