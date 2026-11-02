using Microsoft.AspNetCore.Mvc;
using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Services;

namespace Ordinace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DoctorDto>>> GetAll(CancellationToken ct)
    {
        var doctors = await _doctorService.GetDoctorsAsync(ct);
        return Ok(doctors);
    }

    [HttpGet("{id:guid}/working-hours")]
    public async Task<ActionResult<List<DoctorWorkingHoursDto>>> GetWorkingHours(Guid id, CancellationToken ct)
    {
        var hours = await _doctorService.GetWorkingHoursAsync(id, ct);
        return Ok(hours);
    }

    [HttpPost("{id:guid}/absences")]
    public async Task<ActionResult<List<EmergencyPatientContactDto>>> RegisterAbsence(
        Guid id,
        [FromBody] CreateDoctorAbsenceRequest request,
        CancellationToken ct)
    {
        try
        {
            var emergencyList = await _doctorService.RegisterAbsenceAsync(id, request, ct);
            return Ok(emergencyList);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
