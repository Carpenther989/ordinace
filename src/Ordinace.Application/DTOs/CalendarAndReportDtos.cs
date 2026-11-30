namespace Ordinace.Application.DTOs;

public enum SlotState
{
    Available = 0,
    Occupied = 1,
    OutsideWorkingHours = 2,
    DoctorAbsent = 3
}

public record CalendarAppointmentItemDto(
    Guid AppointmentId,
    DateTime StartTime,
    DateTime EndTime,
    string PatientName,
    string PatientPhone,
    string? ReasonForVisit
);

public record CalendarSlotDto(
    DateTime StartTime,
    DateTime EndTime,
    SlotState State,
    Guid? AppointmentId,
    string? PatientName,
    string? PatientPhone,
    string? ReasonForVisit,
    DateTime? AppointmentStartTime = null,
    DateTime? AppointmentEndTime = null,
    List<CalendarAppointmentItemDto>? Appointments = null
);

public record MonthlyReportDto(
    Guid DoctorId,
    string DoctorName,
    int Year,
    int Month,
    int TotalPoints,
    int TotalAppointments,
    List<ProcedureReportItemDto> Procedures
);

public record ProcedureReportItemDto(
    string ProcedureCode,
    string ProcedureName,
    int TotalCount,
    int PointsPerUnit,
    int TotalPoints
);

public record PatientCancellationSummaryDto(
    string PatientInsuranceId,
    string PatientFirstName,
    string PatientLastName,
    int TotalCancellations,
    DateTime LastCancelledAt,
    List<CancelledAppointmentDetailDto> Details
);

public record CancelledAppointmentDetailDto(
    Guid Id,
    DateTime AppointmentDateTime,
    DateTime BookedAt,
    DateTime CancelledAt,
    string? Reason,
    string DoctorName
);
