using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Application.Interfaces.Services;
using Ordinace.Application.Validators;
using Ordinace.Domain.Entities;
using Ordinace.Domain.Enums;

namespace Ordinace.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IProcedureRepository _procedureRepository;
    private readonly IWorkplaceRepository _workplaceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository,
        IProcedureRepository procedureRepository,
        IWorkplaceRepository workplaceRepository,
        IUnitOfWork unitOfWork)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _procedureRepository = procedureRepository;
        _workplaceRepository = workplaceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
        return a == null ? null : MapToDto(a);
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct = default)
    {
        // 1. Verify Doctor & Patient
        var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId, ct);
        if (doctor == null || !doctor.IsActive)
        {
            throw new KeyNotFoundException("Vybraný lékař neexistuje nebo není aktivní.");
        }

        var patient = await _patientRepository.GetByIdAsync(request.PatientId, ct);
        if (patient == null || patient.IsDeleted)
        {
            throw new KeyNotFoundException("Vybraný pacient neexistuje.");
        }

        // 2. Validate working hours and absence
        var workingHours = await _doctorRepository.GetWorkingHoursByDoctorAsync(request.DoctorId, ct);
        var absences = await _doctorRepository.GetAbsencesByDoctorAsync(
            request.DoctorId,
            request.StartTime.Date,
            request.StartTime.Date.AddDays(1),
            ct);

        var (isValidSchedule, scheduleError) = DoctorWorkingHoursValidator.ValidateAppointmentTime(
            request.StartTime,
            request.EndTime,
            workingHours,
            absences);

        if (!isValidSchedule)
        {
            throw new InvalidOperationException(scheduleError);
        }

        // 3. Application overlap check (Alg. 8.1)
        var overlapping = await _appointmentRepository.GetPlannedOverlappingAppointmentsAsync(
            request.DoctorId,
            request.StartTime,
            request.EndTime,
            null,
            ct);

        if (overlapping.Count > 0)
        {
            throw new InvalidOperationException("Vybraný čas koliduje s existující rezervací.");
        }

        // 4. Create appointment
        var workplaceId = request.WorkplaceId;
        if (workplaceId == Guid.Empty)
        {
            var defaultWp = await _workplaceRepository.GetDefaultWorkplaceAsync(ct);
            workplaceId = defaultWp?.Id ?? Guid.NewGuid();
        }

        var appointment = new Appointment
        {
            DoctorId = request.DoctorId,
            PatientId = request.PatientId,
            WorkplaceId = workplaceId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = AppointmentStatus.Planned,
            ReasonForVisit = request.ReasonForVisit?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _appointmentRepository.AddAsync(appointment, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var created = await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, ct);
        return MapToDto(created!);
    }

    public async Task<bool> CancelAppointmentAsync(Guid id, CancelAppointmentRequest request, CancellationToken ct = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
        if (appointment == null)
            return false;

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            // 1. Snapshot creation in dedicated CancelledAppointment ledger (ADR-03 & Alg. 8.5)
            var cancelled = new CancelledAppointment
            {
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDateTime = appointment.StartTime,
                BookedAt = appointment.CreatedAt,
                CancelledAt = DateTime.UtcNow,
                PatientFirstName = appointment.Patient.FirstName,
                PatientLastName = appointment.Patient.LastName,
                PatientInsuranceId = appointment.Patient.InsuranceId,
                CancellationReason = request.Reason?.Trim()
            };

            await _appointmentRepository.AddCancelledAppointmentAsync(cancelled, ct);

            // 2. Remove active appointment from calendar so slot is instantly freed
            _appointmentRepository.Remove(appointment);

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<bool> CompleteAppointmentAsync(Guid id, CancellationToken ct = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, ct);
        if (appointment == null)
            return false;

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    public async Task<AppointmentDto> RecordProceduresAsync(
        Guid appointmentId,
        RecordProceduresRequest request,
        CancellationToken ct = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(appointmentId, ct);
        if (appointment == null)
        {
            throw new KeyNotFoundException("Návštěva nebyla nalezena.");
        }

        // Rule 3: Temporal causality - procedures cannot be assigned to future or uncompleted visits
        if (appointment.Status != AppointmentStatus.Completed && appointment.StartTime > DateTime.UtcNow)
        {
            throw new InvalidOperationException("Zdravotní výkony nelze vykázat k návštěvě, která dosud neproběhla.");
        }

        // Ensure status is marked completed when recording procedures
        appointment.Status = AppointmentStatus.Completed;
        if (!string.IsNullOrWhiteSpace(request.DoctorNotes))
        {
            appointment.DoctorNotes = request.DoctorNotes.Trim();
        }

        appointment.Procedures.Clear();

        foreach (var item in request.Procedures)
        {
            if (item.Count <= 0) continue;

            var procedure = await _procedureRepository.GetByIdAsync(item.ProcedureId, ct);
            if (procedure == null)
            {
                throw new KeyNotFoundException($"Výkon s ID {item.ProcedureId} nebyl nalezen.");
            }

            appointment.Procedures.Add(new AppointmentProcedure
            {
                AppointmentId = appointmentId,
                ProcedureId = item.ProcedureId,
                Count = item.Count,
                PointsPerUnit = procedure.Points, // Snapshot of points in time of visit
                RecordedAt = DateTime.UtcNow
            });
        }

        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);

        var updated = await _appointmentRepository.GetByIdWithDetailsAsync(appointmentId, ct);
        return MapToDto(updated!);
    }

    private static AppointmentDto MapToDto(Appointment a) => new(
        a.Id,
        a.DoctorId,
        a.Doctor?.FullNameWithTitle ?? string.Empty,
        a.Doctor?.ColorCode ?? "#3b82f6",
        a.PatientId,
        a.Patient?.FullName ?? string.Empty,
        a.Patient?.Phone ?? string.Empty,
        a.Patient?.InsuranceId ?? string.Empty,
        a.WorkplaceId,
        a.Workplace?.Name ?? string.Empty,
        a.StartTime,
        a.EndTime,
        a.Status,
        a.ReasonForVisit,
        a.DoctorNotes,
        a.Procedures.Select(p => new AppointmentProcedureDto(
            p.Id,
            p.ProcedureId,
            p.Procedure?.Code ?? string.Empty,
            p.Procedure?.Name ?? string.Empty,
            p.Count,
            p.PointsPerUnit,
            p.TotalPoints
        )).ToList()
    );
}
