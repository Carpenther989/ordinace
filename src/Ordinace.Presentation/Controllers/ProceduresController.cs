using Microsoft.AspNetCore.Mvc;
using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;

namespace Ordinace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProceduresController : ControllerBase
{
    private readonly IProcedureRepository _procedureRepository;

    public ProceduresController(IProcedureRepository procedureRepository)
    {
        _procedureRepository = procedureRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<MedicalProcedureDto>>> GetAll(CancellationToken ct)
    {
        var procedures = await _procedureRepository.GetAllActiveAsync(ct);
        return Ok(procedures.Select(p => new MedicalProcedureDto(
            p.Id,
            p.Code,
            p.Name,
            p.Points,
            p.Description
        )).ToList());
    }
}

[ApiController]
[Route("api/[controller]")]
public class WorkplacesController : ControllerBase
{
    private readonly IWorkplaceRepository _workplaceRepository;

    public WorkplacesController(IWorkplaceRepository workplaceRepository)
    {
        _workplaceRepository = workplaceRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var wp = await _workplaceRepository.GetAllActiveAsync(ct);
        return Ok(wp);
    }
}
