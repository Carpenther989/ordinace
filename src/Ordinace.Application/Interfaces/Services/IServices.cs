using Ordinace.Application.DTOs;

namespace Ordinace.Application.Interfaces.Services;

public interface IPatientService
{
    Task<List<PatientDto>> SearchPatientsAsync(string query, CancellationToken ct = default);
    Task<PatientDto?> GetPatientByIdAsync(Guid id, CancellationToken ct = default);
    Task<PatientDto> CreatePatientAsync(CreatePatientRequest request, CancellationToken ct = default);
    Task<PatientDto> UpdatePatientAsync(Guid id, UpdatePatientRequest request, CancellationToken ct = default);
    Task<bool> DeletePatientAsync(Guid id, CancellationToken ct = default); // Soft-delete
}

public interface IDoctorService
{
    Task<List<DoctorDto>> GetDoctorsAsync(CancellationToken ct = default);
    Task<List<DoctorWorkingHoursDto>> GetWorkingHoursAsync(Guid doctorId, CancellationToken ct = default);
    Task<List<EmergencyPatientContactDto>> RegisterAbsenceAsync(Guid doctorId, CreateDoctorAbsenceRequest request, CancellationToken ct = default);
}

public interface IAppointmentService
{
    Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken ct = default);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct = default);
    Task<bool> CancelAppointmentAsync(Guid id, CancelAppointmentRequest request, CancellationToken ct = default);
    Task<bool> CompleteAppointmentAsync(Guid id, CancellationToken ct = default);
    Task<AppointmentDto> RecordProceduresAsync(Guid appointmentId, RecordProceduresRequest request, CancellationToken ct = default);
}

public interface ICalendarService
{
    Task<List<CalendarSlotDto>> GetWeeklyCalendarSlotsAsync(Guid doctorId, DateOnly weekStartDate, int slotDurationMinutes = 15, CancellationToken ct = default);
    Task<CalendarSlotDto?> FindNearestAvailableSlotAsync(Guid doctorId, DateTime fromDateTime, int durationMinutes = 15, bool? morningOnly = null, CancellationToken ct = default);
}

public interface IReportService
{
    Task<MonthlyReportDto> GetMonthlyInsuranceReportAsync(Guid doctorId, int year, int month, CancellationToken ct = default);
    Task<List<PatientCancellationSummaryDto>> GetCancellationReportAsync(int year, CancellationToken ct = default);
    Task<PatientCancellationSummaryDto?> GetPatientCancellationHistoryAsync(string insuranceId, CancellationToken ct = default);
}
