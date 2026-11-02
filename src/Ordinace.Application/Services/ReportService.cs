using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Application.Interfaces.Services;
using Ordinace.Domain.Enums;

namespace Ordinace.Application.Services;

public class ReportService : IReportService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;

    public ReportService(IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
    }

    public async Task<MonthlyReportDto> GetMonthlyInsuranceReportAsync(
        Guid doctorId,
        int year,
        int month,
        CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, ct);
        if (doctor == null)
        {
            throw new KeyNotFoundException($"Lékař s ID {doctorId} nebyl nalezen.");
        }

        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);

        var appointments = await _appointmentRepository.GetAppointmentsForCalendarAsync(doctorId, startDate, endDate, ct);

        // Filter completed appointments per Rule 3 and Alg. 8.4
        var completed = appointments.Where(a => a.Status == AppointmentStatus.Completed).ToList();

        var procedureAggregates = completed
            .SelectMany(a => a.Procedures)
            .GroupBy(p => new { p.Procedure.Code, p.Procedure.Name, p.PointsPerUnit })
            .Select(g => new ProcedureReportItemDto(
                g.Key.Code,
                g.Key.Name,
                g.Sum(x => x.Count),
                g.Key.PointsPerUnit,
                g.Sum(x => x.TotalPoints)
            ))
            .OrderBy(x => x.ProcedureCode)
            .ToList();

        var totalPoints = procedureAggregates.Sum(x => x.TotalPoints);

        return new MonthlyReportDto(
            doctor.Id,
            doctor.FullNameWithTitle,
            year,
            month,
            totalPoints,
            completed.Count,
            procedureAggregates
        );
    }

    public async Task<List<PatientCancellationSummaryDto>> GetCancellationReportAsync(int year, CancellationToken ct = default)
    {
        var records = await _appointmentRepository.GetCancelledAppointmentsAsync(year, ct);

        var grouped = records
            .GroupBy(c => new { c.PatientInsuranceId, c.PatientFirstName, c.PatientLastName })
            .Select(g => new PatientCancellationSummaryDto(
                g.Key.PatientInsuranceId,
                g.Key.PatientFirstName,
                g.Key.PatientLastName,
                g.Count(),
                g.Max(x => x.CancelledAt),
                g.Select(x => new CancelledAppointmentDetailDto(
                    x.Id,
                    x.AppointmentDateTime,
                    x.BookedAt,
                    x.CancelledAt,
                    x.CancellationReason,
                    x.Doctor?.FullNameWithTitle ?? "Neznámý lékař"
                )).OrderByDescending(x => x.CancelledAt).ToList()
            ))
            .OrderByDescending(x => x.TotalCancellations)
            .ThenBy(x => x.PatientLastName)
            .ToList();

        return grouped;
    }

    public async Task<PatientCancellationSummaryDto?> GetPatientCancellationHistoryAsync(string insuranceId, CancellationToken ct = default)
    {
        var records = await _appointmentRepository.GetCancelledAppointmentsByPatientAsync(insuranceId, ct);
        if (records.Count == 0) return null;

        var first = records[0];
        return new PatientCancellationSummaryDto(
            first.PatientInsuranceId,
            first.PatientFirstName,
            first.PatientLastName,
            records.Count,
            records.Max(x => x.CancelledAt),
            records.Select(x => new CancelledAppointmentDetailDto(
                x.Id,
                x.AppointmentDateTime,
                x.BookedAt,
                x.CancelledAt,
                x.CancellationReason,
                x.Doctor?.FullNameWithTitle ?? "Neznámý lékař"
            )).OrderByDescending(x => x.CancelledAt).ToList()
        );
    }
}
