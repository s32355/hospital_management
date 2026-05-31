using hospital_management.DTOs;
using hospital_management.Exceptions;
using hospital_management.Services;
using Microsoft.AspNetCore.Mvc;

namespace hospital_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientsService _service;

    public PatientsController(IPatientsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var patients = await _service.GetPatientsAsync(search);
        return Ok(patients);
    }

    [HttpPost("{pesel}/bedassignents")]
    public async Task<IActionResult> AssignBed(string pesel, [FromBody] BedAssignmentPayload payload)
    {
        try
        {
            var created = await _service.AssignBedAsync(pesel, payload);
            return Created($"/api/patients/{pesel}/bedassignents/{created.Id}", created);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    } 
}