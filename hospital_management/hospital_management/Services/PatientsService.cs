using System.Globalization;
using hospital_management.Context;
using hospital_management.DTOs;
using hospital_management.Exceptions;
using hospital_management.Models;
using Microsoft.EntityFrameworkCore;

namespace hospital_management.Services;

public class PatientsService : IPatientsService
{
    private readonly HospitalManagementDbContext _context;
    
    public PatientsService(HospitalManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(p => 
                EF.Functions.Like(p.FirstName, pattern) ||  
                EF.Functions.Like(p.LastName, pattern));
        }

        return await query.Select(p => new PatientDto
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex ? "Male" : "Female",
            Admissions = p.Admissions.Select(a => new AdmissionDto
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardDto
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),
            BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDto
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = new BedDto
                {
                    Id = ba.Bed.Id,
                    BedType = new BedTypeDto
                    {
                        Id = ba.Bed.BedType.Id,
                        Name = ba.Bed.BedType.Name,
                        Description = ba.Bed.BedType.Description
                    },
                    Room = new RoomDto
                    {
                        Id = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward = new WardDto
                        {
                            Id = ba.Bed.Room.Ward.Id,
                            Name = ba.Bed.Room.Ward.Name,
                            Description = ba.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        }).ToListAsync();
    }

    public async Task<BedAssignmentDto> AssignBedAsync(string pesel, BedAssignmentPayload payload)
    {
        var patientExists = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            throw new NotFoundException($"Patient with PESEL '{pesel}' not found");
        }

        var ward = await _context.Wards.FirstOrDefaultAsync(w => w.Name == payload.Ward);
        if (ward == null)
        {
            throw new NotFoundException($"Ward '{payload.Ward}' not found");
        }

        var bedType = await _context.BedTypes.FirstOrDefaultAsync(bt => bt.Name == payload.BedType);
        if (bedType == null)
        {
            throw new NotFoundException($"BedType '{payload.BedType}' not found");
        }

        var availableBed = await _context.Beds
            .Where(b => b.BedTypeId == bedType.Id)
            .Where(b => b.Room.WardId == ward.Id)
            .Where(b => !b.BedAssignments.Any(ba =>
                (payload.To == null || ba.From < payload.To) &&
                (ba.To == null || ba.To > payload.From)))
            .FirstOrDefaultAsync();

        if (availableBed == null)
        {
            throw new NotFoundException(
                $"No available bed of type '{payload.BedType}' in ward '{payload.Ward}' for given period"
            );
        }

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = payload.From,
            To = payload.To,
        };

        _context.BedAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return new BedAssignmentDto
        {
            Id = assignment.Id,
            From = assignment.From,
            To = assignment.To,
            Bed =  new BedDto
            {
                Id = assignment.Bed.Id,
            }
        };
    }
}