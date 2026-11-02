using Microsoft.AspNetCore.Mvc;
using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Services;

namespace Ordinace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id, CancellationToken ct)
    {
        var app = await _appointmentService.GetAppointmentByIdAsync(id, ct);
        if (app == null) return NotFound("Rezervace nebyla nalezena.");
        return Ok(app);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _appointmentService.CreateAppointmentAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAppointmentRequest request, CancellationToken ct)
    {
        var success = await _appointmentService.CancelAppointmentAsync(id, request, ct);
        if (!success) return NotFound("Rezervace nebyla nalezena.");
        return Ok(new { message = "Rezervace byla úspěšně zrušena a slot byl uvolněn." });
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        var success = await _appointmentService.CompleteAppointmentAsync(id, ct);
        if (!success) return NotFound("Rezervace nebyla nalezena.");
        return Ok(new { message = "Návštěva byla označena jako proběhlá." });
    }

    [HttpPost("{id:guid}/procedures")]
    public async Task<ActionResult<AppointmentDto>> RecordProcedures(
        Guid id,
        [FromBody] RecordProceduresRequest request,
        CancellationToken ct)
    {
        try
        {
            var updated = await _appointmentService.RecordProceduresAsync(id, request, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
