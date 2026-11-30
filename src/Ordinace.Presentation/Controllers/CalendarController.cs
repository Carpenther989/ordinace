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
    public async Task<ActionResult> GetWeeklySlots(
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
        var formattedSlots = slots.Select(s => new
        {
            startTime = s.StartTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            endTime = s.EndTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            state = s.State,
            appointmentId = s.AppointmentId,
            patientName = s.PatientName,
            patientPhone = s.PatientPhone,
            reasonForVisit = s.ReasonForVisit,
            appointmentStartTime = s.AppointmentStartTime?.ToString("yyyy-MM-ddTHH:mm:ss"),
            appointmentEndTime = s.AppointmentEndTime?.ToString("yyyy-MM-ddTHH:mm:ss"),
            appointments = s.Appointments?.Select(a => new
            {
                appointmentId = a.AppointmentId,
                startTime = a.StartTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                endTime = a.EndTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                patientName = a.PatientName,
                patientPhone = a.PatientPhone,
                reasonForVisit = a.ReasonForVisit
            })
        });
        return Ok(formattedSlots);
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
        // In Docker container, system time might be UTC while clinic schedules are in Prague local time (UTC+1)
        try
        {
            var pragueTz = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
            from = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pragueTz);
        }
        catch
        {
            try
            {
                var pragueTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Prague");
                from = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pragueTz);
            }
            catch
            {
                from = fromDateTime ?? DateTime.Now;
            }
        }
        if (fromDateTime.HasValue) from = fromDateTime.Value;
        var slot = await _calendarService.FindNearestAvailableSlotAsync(doctorId, from, durationMinutes, morningOnly, ct);

        if (slot == null)
        {
            return NotFound("V následujících 30 dnech nebyl nalezen žádný volný termín odpovídající zadaným kritériím.");
        }

        // Return ISO formatted string with Kind=Unspecified to avoid timezone offset shifts in browser
        return Ok(new
        {
            startTime = slot.StartTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            endTime = slot.EndTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            state = slot.State,
            appointmentId = slot.AppointmentId,
            patientName = slot.PatientName,
            patientPhone = slot.PatientPhone,
            reasonForVisit = slot.ReasonForVisit
        });
    }
}
