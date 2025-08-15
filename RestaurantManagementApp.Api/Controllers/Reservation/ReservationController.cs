namespace RestaurantManagementApp.Api.Controllers.Reservation;

[Route("api/[controller]")]
[ApiController]
public class ReservationController : BaseController
{
    private readonly IReservationService _reservationService;
    private readonly IEmailService _emailService;

    public ReservationController(IReservationService reservationService,
        IEmailService emailService)
    {
        _reservationService = reservationService;
        _emailService = emailService;
    }
    
    [SwaggerOperation(Summary = "Get all reservations")]
    [HttpGet]
    public async Task<IActionResult> GetReservations()
    {
        var result = await _reservationService.GetReservationsAsync();
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Get reservation by id")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetReservationById(Guid id)
    {
        var result = await _reservationService.GetReservationByIdAsync(id);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Create a reservation")]
    [HttpPost]
    public async Task<IActionResult> CreateReservation(
        [FromBody] CreateReservationDto createReservationDto
    )
    {
        var result = await _reservationService.CreateReservationAsync(createReservationDto);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        
        var reservation = result.Data;
        var email = await _emailService.SendEmailAsync(reservation);
        
        return Ok(email);
    }
    
    [SwaggerOperation(Summary = "Update an existing reservation")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateReservation(
        Guid id,
        [FromBody] UpdateReservationDto updateReservationDto
    )
    {
        var result = await _reservationService.UpdateReservationAsync(id, updateReservationDto);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Update reservation status")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateReservationStatus(Guid id, [FromQuery] bool status)
    {
        var result = await _reservationService.UpdateReservationStatusAsync(id, status);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Update reservation table")]
    [HttpPatch("{id}/table/{tableid}")]
    public async Task<IActionResult> UpdateReservationTable(Guid id, [FromQuery] Guid tableId)
    {
        var result = await _reservationService.UpdateReservationTableAsync(id, tableId);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Update reservation booking slot")]
    [HttpPatch("{id}/booking-slot/{bookingSlotId}")]
    public async Task<IActionResult> UpdateReservationBookingSlot(Guid id, [FromQuery] Guid bookingSlotId)
    {
        var result = await _reservationService.UpdateReservationBookingSlotAsync(id, bookingSlotId);
        return Content(result);
    }
    
    [SwaggerOperation(Summary = "Delete a reservation")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservation(Guid id)
    {
        var result = await _reservationService.DeleteReservationAsync(id);
        return Content(result);
    }

    [SwaggerOperation(Summary = "Search reservations by reservation number or date")]
    [HttpGet("search")]
    public async Task<IActionResult> GetReservationsByCustomer([FromQuery] string? reservationNumber, 
                                                                [FromQuery] DateOnly? date)
    {
        if (string.IsNullOrWhiteSpace(reservationNumber) || date == null)
        {
            return BadRequest("Need reservation number or date");
        }
        var result = await _reservationService.GetReservationsWithQueryValuesAsync(reservationNumber, date);
        return Content(result);
    }
}