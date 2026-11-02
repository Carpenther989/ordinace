using Ordinace.Domain.Enums;

namespace Ordinace.Application.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid DoctorId,
    string DoctorName,
    string DoctorColor,
    Guid PatientId,
    string PatientName,
    string PatientPhone,
    string PatientInsuranceId,
    Guid WorkplaceId,
    string WorkplaceName,
    DateTime StartTime,
    DateTime EndTime,
    AppointmentStatus Status,
    string? ReasonForVisit,
    string? DoctorNotes,
    List<AppointmentProcedureDto> Procedures
);

public record CreateAppointmentRequest(
    Guid DoctorId,
    Guid PatientId,
    Guid WorkplaceId,
    DateTime StartTime,
    DateTime EndTime,
    string? ReasonForVisit
);

public record CancelAppointmentRequest(
    string? Reason
);

public record MedicalProcedureDto(
    Guid Id,
    string Code,
    string Name,
    int Points,
    string? Description
);

public record AppointmentProcedureDto(
    Guid Id,
    Guid ProcedureId,
    string ProcedureCode,
    string ProcedureName,
    int Count,
    int PointsPerUnit,
    int TotalPoints
);

public record RecordProcedureItem(
    Guid ProcedureId,
    int Count
);

public record RecordProceduresRequest(
    List<RecordProcedureItem> Procedures,
    string? DoctorNotes
);
