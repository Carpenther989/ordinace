using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Application.Interfaces.Services;
using Ordinace.Domain.Entities;

namespace Ordinace.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DoctorService(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository,
        IUnitOfWork unitOfWork)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DoctorDto>> GetDoctorsAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepository.GetAllActiveAsync(ct);
        return doctors.Select(d => new DoctorDto(
            d.Id,
            d.FirstName,
            d.LastName,
            d.Title,
            d.Phone,
            d.Email,
            d.ColorCode,
            d.IsActive
        )).ToList();
    }

    public async Task<List<DoctorWorkingHoursDto>> GetWorkingHoursAsync(Guid doctorId, CancellationToken ct = default)
    {
        var hours = await _doctorRepository.GetWorkingHoursByDoctorAsync(doctorId, ct);
        return hours.Select(wh => new DoctorWorkingHoursDto(
            wh.Id,
            wh.DoctorId,
            wh.WorkplaceId,
            wh.Workplace?.Name ?? "Ordinace Na Vyhlídce",
            wh.DayOfWeek,
            wh.StartTime,
            wh.EndTime
        )).ToList();
    }

    public async Task<List<EmergencyPatientContactDto>> RegisterAbsenceAsync(
        Guid doctorId,
        CreateDoctorAbsenceRequest request,
        CancellationToken ct = default)
    {
        if (request.StartTime >= request.EndTime)
        {
            throw new ArgumentException("Začátek absence musí být před koncem absence.");
        }

        var doctor = await _doctorRepository.GetByIdAsync(doctorId, ct);
        if (doctor == null)
        {
            throw new KeyNotFoundException($"Lékař s ID {doctorId} nebyl nalezen.");
        }

        var absence = new DoctorAbsence
        {
            DoctorId = doctorId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? "Nemoc / Omluvená nepřítomnost" : request.Reason.Trim(),
            IsResolved = false
        };

        await _doctorRepository.AddAbsenceAsync(absence, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        // Find affected appointments for emergency call list (ADR-05 & Alg. 8.3)
        var affectedAppointments = await _appointmentRepository.GetDoctorAppointmentsInIntervalAsync(
            doctorId,
            request.StartTime,
            request.EndTime,
            ct);

        return affectedAppointments.Select(a => new EmergencyPatientContactDto(
            a.Id,
            a.StartTime,
            a.EndTime,
            a.PatientId,
            a.Patient.FullName,
            a.Patient.Phone,
            a.Patient.InsuranceId,
            a.ReasonForVisit
        )).OrderBy(x => x.AppointmentStartTime).ToList();
    }
}
