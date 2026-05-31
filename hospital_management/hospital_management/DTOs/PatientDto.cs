using hospital_management.Models;

namespace hospital_management.DTOs;

public class PatientDto
{
    public string Pesel { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Sex { get; set; }
    public List<AdmissionDto> Admissions { get; set; } = [];
    public List<BedAssignmentDto> BedAssignments { get; set; } = [];
}