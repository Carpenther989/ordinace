using Microsoft.AspNetCore.Mvc;
using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Services;

namespace Ordinace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalendarController : ControllerBase
{
    private readonly ICalendarService _calendarService;

    public CalendarController(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    [HttpGet("slots")]
    public async Task<ActionResult<List<CalendarSlotDto>>> GetWeeklySlots(
        [FromQuery] Guid doctorId,
        [FromQuery] DateOnly? weekStartDate,
        [FromQuery] int slotDurationMinutes = 15,
        CancellationToken ct = default)
    {
        var startDate = weekStartDate ?? DateOnly.FromDateTime(DateTime.Today);
        // Find Monday of the current week
        int diff = (7 + (int)startDate.DayOfWeek - (int)DayOfWeek.Monday) % 7;
        var monday = startDate.AddDays(-diff);

        var slots = await _calendarService.GetWeeklyCalendarSlotsAsync(doctorId, monday, slotDurationMinutes, ct);
        return Ok(slots);
    }

    [HttpGet("nearest")]
    public async Task<ActionResult<CalendarSlotDto>> FindNearest(
        [FromQuery] Guid doctorId,
        [FromQuery] DateTime? fromDateTime,
        [FromQuery] int durationMinutes = 15,
        [FromQuery] bool? morningOnly = null,
        CancellationToken ct = default)
    {
        var from = fromDateTime ?? DateTime.Now;
        var slot = await _calendarService.FindNearestAvailableSlotAsync(doctorId, from, durationMinutes, morningOnly, ct);

        if (slot == null)
        {
            return NotFound("V následujících 30 dnech nebyl nalezen žádný volný termín odpovídající zadaným kritériím.");
        }

        return Ok(slot);
    }
}
