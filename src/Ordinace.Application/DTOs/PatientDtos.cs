namespace Ordinace.Application.DTOs;

public record PatientDto(
    Guid Id,
    string InsuranceId,
    string FirstName,
    string LastName,
    int BirthYear,
    string Phone,
    string Email,
    string InsuranceCompanyCode,
    string? Note,
    bool IsDeleted,
    DateTime CreatedAt
);

public record CreatePatientRequest(
    string InsuranceId,
    string FirstName,
    string LastName,
    int BirthYear,
    string Phone,
    string Email,
    string InsuranceCompanyCode,
    string? Note
);

public record UpdatePatientRequest(
    string FirstName,
    string LastName,
    int BirthYear,
    string Phone,
    string Email,
    string InsuranceCompanyCode,
    string? Note
);
