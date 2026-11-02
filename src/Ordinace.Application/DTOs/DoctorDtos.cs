namespace Ordinace.Application.DTOs;

public record DoctorDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Title,
    string Phone,
    string Email,
    string ColorCode,
    bool IsActive
);

public record DoctorWorkingHoursDto(
    Guid Id,
    Guid DoctorId,
    Guid WorkplaceId,
    string WorkplaceName,
    int DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime
);

public record CreateDoctorAbsenceRequest(
    DateTime StartTime,
    DateTime EndTime,
    string Reason
);

public record EmergencyPatientContactDto(
    Guid AppointmentId,
    DateTime AppointmentStartTime,
    DateTime AppointmentEndTime,
    Guid PatientId,
    string PatientFullName,
    string PatientPhone,
    string PatientInsuranceId,
    string? ReasonForVisit
);
