using RestaurantManagementApp.Dtos.Features.User;

namespace RestaurantManagementApp.Api.Controllers.User;

[Route("api/[controller]")]
[ApiController]

public class CustomerController : BaseController
{
    private readonly ICustomerService _customerService;
    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    
    [SwaggerOperation(Summary = "Get all customers")]
    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var result = await _customerService.GetAllCustomers();
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Get customer by id")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(Guid id)
    {
        var result = await _customerService.GetCustomerById(id);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Create a new customer")]
    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto customerDto)
    {
        var result = await _customerService.CreateCustomer(customerDto);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Update an existing customer")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] UpdateCustomerDto updateCustomerDto)
    {
        var result = await _customerService.UpdateCustomer(id, updateCustomerDto);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Delete a customer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        var result = await _customerService.DeleteCustomer(id);
        return Content(result);
    }
}