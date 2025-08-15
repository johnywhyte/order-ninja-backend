using Microsoft.OpenApi.Extensions;

namespace RestaurantManagementApp.Api.Controllers.Queue;

[Route("api/[controller]")]
[ApiController]
public class QueueController : BaseController
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }
    
    [SwaggerOperation(Summary = "Get All Queue Items")]
    [HttpGet]
    public async Task<IActionResult> GetAllQueues([FromQuery] string? queueStatus = null)
    {
        QueueStatus status = null;
        if (queueStatus is not null)
        {
             status =  QueueStatus.FromName(queueStatus);
             if (status is null) return BadRequest("Invalid Queue Status");
        }
        var result = await _queueService.GetAllQueuesAsync(status);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Get Queues by Restaurant Id")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetQueueById(Guid id)
    {
        var result = await _queueService.GetQueueByIdAsync(id);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Get Queue by Customer Name")]
    [HttpGet("{customer}")]
    public async Task<IActionResult> GetQueueByCustomerName(string customerName)
    {
        var result = await _queueService.GetQueueByCustomerNameAsync(customerName);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Register New Queue")]
    [HttpPost]
    public async Task<IActionResult> CreateQueue(
        [FromBody] CreateQueueDto createQueue
    )
    {
        var result = await _queueService.CreateQueueAsync(createQueue);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Rotate to Next Queue Item When Table Available")]
    [HttpPatch]
    public async Task<IActionResult> UpdateQueueStatus()
    {
        var result = await _queueService.UpdateQueueStatusAsync();
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Delete Queue Item")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQueue(Guid id)
    {
        var result = await _queueService.DeleteQueueAsync(id);
        return Content(result);
    }
}