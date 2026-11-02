using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Application.Interfaces.Services;
using Ordinace.Application.Validators;
using Ordinace.Domain.Entities;

namespace Ordinace.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PatientService(IPatientRepository patientRepository, IUnitOfWork unitOfWork)
    {
        _patientRepository = patientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PatientDto>> SearchPatientsAsync(string query, CancellationToken ct = default)
    {
        var patients = await _patientRepository.SearchAsync(query, 20, ct);
        return patients.Select(MapToDto).ToList();
    }

    public async Task<PatientDto?> GetPatientByIdAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        return patient == null ? null : MapToDto(patient);
    }

    public async Task<PatientDto> CreatePatientAsync(CreatePatientRequest request, CancellationToken ct = default)
    {
        var normalizedInsuranceId = InsuranceIdValidator.Normalize(request.InsuranceId);
        if (!InsuranceIdValidator.IsValid(normalizedInsuranceId))
        {
            throw new ArgumentException("Neplatný formát rodného čísla / identifikátoru pojištěnce.");
        }

        if (await _patientRepository.ExistsWithInsuranceIdAsync(normalizedInsuranceId, null, ct))
        {
            throw new InvalidOperationException($"Pacient s rodným číslem {normalizedInsuranceId} již v evidenci existuje.");
        }

        var patient = new Patient
        {
            InsuranceId = normalizedInsuranceId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            BirthYear = request.BirthYear,
            Phone = request.Phone.Trim(),
            Email = request.Email?.Trim() ?? string.Empty,
            InsuranceCompanyCode = request.InsuranceCompanyCode.Trim(),
            Note = request.Note?.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        await _patientRepository.AddAsync(patient, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(patient);
    }

    public async Task<PatientDto> UpdatePatientAsync(Guid id, UpdatePatientRequest request, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient == null)
        {
            throw new KeyNotFoundException($"Pacient s ID {id} nebyl nalezen.");
        }

        patient.FirstName = request.FirstName.Trim();
        patient.LastName = request.LastName.Trim();
        patient.BirthYear = request.BirthYear;
        patient.Phone = request.Phone.Trim();
        patient.Email = request.Email?.Trim() ?? string.Empty;
        patient.InsuranceCompanyCode = request.InsuranceCompanyCode.Trim();
        patient.Note = request.Note?.Trim();

        _patientRepository.Update(patient);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(patient);
    }

    public async Task<bool> DeletePatientAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient == null)
            return false;

        // Soft-delete per Rule 4
        patient.IsDeleted = true;
        _patientRepository.Update(patient);
        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    private static PatientDto MapToDto(Patient p) => new(
        p.Id,
        p.InsuranceId,
        p.FirstName,
        p.LastName,
        p.BirthYear,
        p.Phone,
        p.Email,
        p.InsuranceCompanyCode,
        p.Note,
        p.IsDeleted,
        p.CreatedAt
    );
}
