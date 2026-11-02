using Microsoft.AspNetCore.Mvc;
using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Services;

namespace Ordinace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlyReportDto>> GetMonthlyReport(
        [FromQuery] Guid doctorId,
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
    {
        try
        {
            var report = await _reportService.GetMonthlyInsuranceReportAsync(doctorId, year, month, ct);
            return Ok(report);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("cancellations")]
    public async Task<ActionResult<List<PatientCancellationSummaryDto>>> GetCancellations(
        [FromQuery] int? year,
        CancellationToken ct)
    {
        var y = year ?? DateTime.Now.Year;
        var stats = await _reportService.GetCancellationReportAsync(y, ct);
        return Ok(stats);
    }

    [HttpGet("cancellations/patient/{insuranceId}")]
    public async Task<ActionResult<PatientCancellationSummaryDto>> GetPatientCancellations(
        string insuranceId,
        CancellationToken ct)
    {
        var result = await _reportService.GetPatientCancellationHistoryAsync(insuranceId, ct);
        if (result == null) return NotFound("Pro daného pacienta nebyly nalezeny žádné záznamy o zrušení.");
        return Ok(result);
    }
}
