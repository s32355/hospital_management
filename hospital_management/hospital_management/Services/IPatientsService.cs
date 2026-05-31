using hospital_management.DTOs;

namespace hospital_management.Services;

public interface IPatientsService
{
    Task<List<PatientDto>> GetPatientsAsync(string? search);
    Task<BedAssignmentDto> AssignBedAsync(string pesel, BedAssignmentPayload payload);
}