using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Domain.Entities;
using Ordinace.Domain.Enums;

namespace Ordinace.Persistence.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly OrdinaceDbContext _db;

    public PatientRepository(OrdinaceDbContext db)
    {
        _db = db;
    }

    public Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.Patients.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<Patient?> GetByInsuranceIdAsync(string insuranceId, CancellationToken ct = default)
    {
        return _db.Patients.FirstOrDefaultAsync(p => p.InsuranceId == insuranceId, ct);
    }

    public Task<List<Patient>> SearchAsync(string query, int limit = 20, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return _db.Patients.OrderBy(p => p.LastName).Take(limit).ToListAsync(ct);
        }

        var q = query.Trim().ToLower();
        return _db.Patients
            .Where(p => p.LastName.ToLower().Contains(q) ||
                        p.FirstName.ToLower().Contains(q) ||
                        p.Phone.Contains(q) ||
                        p.InsuranceId.Contains(q))
            .OrderBy(p => p.LastName)
            .Take(limit)
            .ToListAsync(ct);
    }

    public Task<bool> ExistsWithInsuranceIdAsync(string insuranceId, Guid? excludePatientId = null, CancellationToken ct = default)
    {
        return _db.Patients
            .AnyAsync(p => p.InsuranceId == insuranceId && (!excludePatientId.HasValue || p.Id != excludePatientId.Value), ct);
    }

    public Task<List<Patient>> FindPotentialDuplicatesAsync(string lastName, string phone, Guid? excludePatientId = null, CancellationToken ct = default)
    {
        var lName = lastName.Trim().ToLower();
        var ph = phone.Trim();

        return _db.Patients
            .Where(p => (!excludePatientId.HasValue || p.Id != excludePatientId.Value) &&
                        (p.LastName.ToLower() == lName || p.Phone == ph))
            .ToListAsync(ct);
    }

    public async Task AddAsync(Patient patient, CancellationToken ct = default)
    {
        await _db.Patients.AddAsync(patient, ct);
    }

    public void Update(Patient patient)
    {
        _db.Patients.Update(patient);
    }
}

public class DoctorRepository : IDoctorRepository
{
    private readonly OrdinaceDbContext _db;

    public DoctorRepository(OrdinaceDbContext db)
    {
        _db = db;
    }

    public Task<List<Doctor>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.LastName).ToListAsync(ct);
    }

    public Task<Doctor?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.Doctors.FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public Task<List<DoctorWorkingHours>> GetWorkingHoursByDoctorAsync(Guid doctorId, CancellationToken ct = default)
    {
        return _db.DoctorWorkingHours
            .Include(wh => wh.Workplace)
            .Where(wh => wh.DoctorId == doctorId)
            .OrderBy(wh => wh.DayOfWeek)
            .ThenBy(wh => wh.StartTime)
            .ToListAsync(ct);
    }

    private static DateTime ToLocalClinicKind(DateTime dt) =>
        DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

    public Task<List<DoctorAbsence>> GetAbsencesByDoctorAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromUtc = ToLocalClinicKind(from);
        var toUtc = ToLocalClinicKind(to);

        return _db.DoctorAbsences
            .Where(a => a.DoctorId == doctorId && a.StartTime < toUtc && a.EndTime > fromUtc)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task AddAbsenceAsync(DoctorAbsence absence, CancellationToken ct = default)
    {
        await _db.DoctorAbsences.AddAsync(absence, ct);
    }
}

public class WorkplaceRepository : IWorkplaceRepository
{
    private readonly OrdinaceDbContext _db;

    public WorkplaceRepository(OrdinaceDbContext db)
    {
        _db = db;
    }

    public Task<List<Workplace>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return _db.Workplaces.Where(w => w.IsActive).ToListAsync(ct);
    }

    public Task<Workplace?> GetDefaultWorkplaceAsync(CancellationToken ct = default)
    {
        return _db.Workplaces.FirstOrDefaultAsync(w => w.IsActive, ct);
    }
}

public class AppointmentRepository : IAppointmentRepository
{
    private readonly OrdinaceDbContext _db;

    public AppointmentRepository(OrdinaceDbContext db)
    {
        _db = db;
    }

    private static DateTime ToLocalClinicKind(DateTime dt) =>
        DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.Appointments.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public Task<Appointment?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
    {
        return _db.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Workplace)
            .Include(a => a.Procedures)
                .ThenInclude(p => p.Procedure)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public Task<List<Appointment>> GetPlannedOverlappingAppointmentsAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeAppointmentId = null,
        CancellationToken ct = default)
    {
        var startUtc = ToLocalClinicKind(startTime);
        var endUtc = ToLocalClinicKind(endTime);

        // Half-open interval intersection: start < endTime && end > startTime
        return _db.Appointments
            .Where(a => a.DoctorId == doctorId &&
                        a.Status == AppointmentStatus.Planned &&
                        (!excludeAppointmentId.HasValue || a.Id != excludeAppointmentId.Value) &&
                        a.StartTime < endUtc &&
                        a.EndTime > startUtc)
            .ToListAsync(ct);
    }

    public Task<List<Appointment>> GetAppointmentsForCalendarAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromUtc = ToLocalClinicKind(from);
        var toUtc = ToLocalClinicKind(to);

        return _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Procedures)
                .ThenInclude(p => p.Procedure)
            .Where(a => a.DoctorId == doctorId && a.StartTime < toUtc && a.EndTime > fromUtc)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public Task<List<Appointment>> GetDoctorAppointmentsInIntervalAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromUtc = ToLocalClinicKind(from);
        var toUtc = ToLocalClinicKind(to);

        return _db.Appointments
            .Include(a => a.Patient)
            .Where(a => a.DoctorId == doctorId &&
                        a.Status == AppointmentStatus.Planned &&
                        a.StartTime < toUtc &&
                        a.EndTime > fromUtc)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        await _db.Appointments.AddAsync(appointment, ct);
    }

    public void Remove(Appointment appointment)
    {
        _db.Appointments.Remove(appointment);
    }

    public async Task AddCancelledAppointmentAsync(CancelledAppointment cancelledAppointment, CancellationToken ct = default)
    {
        await _db.CancelledAppointments.AddAsync(cancelledAppointment, ct);
    }

    public Task<List<CancelledAppointment>> GetCancelledAppointmentsAsync(int year, CancellationToken ct = default)
    {
        return _db.CancelledAppointments
            .Include(c => c.Doctor)
            .Where(c => c.CancelledAt.Year == year)
            .OrderByDescending(c => c.CancelledAt)
            .ToListAsync(ct);
    }

    public Task<List<CancelledAppointment>> GetCancelledAppointmentsByPatientAsync(string insuranceId, CancellationToken ct = default)
    {
        return _db.CancelledAppointments
            .Include(c => c.Doctor)
            .Where(c => c.PatientInsuranceId == insuranceId)
            .OrderByDescending(c => c.CancelledAt)
            .ToListAsync(ct);
    }
}

public class ProcedureRepository : IProcedureRepository
{
    private readonly OrdinaceDbContext _db;

    public ProcedureRepository(OrdinaceDbContext db)
    {
        _db = db;
    }

    public Task<List<MedicalProcedure>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return _db.MedicalProcedures.Where(p => p.IsActive).OrderBy(p => p.Code).ToListAsync(ct);
    }

    public Task<MedicalProcedure?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.MedicalProcedures.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<MedicalProcedure?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        return _db.MedicalProcedures.FirstOrDefaultAsync(p => p.Code == code, ct);
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly OrdinaceDbContext _db;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(OrdinaceDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null) return;
        _transaction = await _db.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction == null) return;
        await _transaction.CommitAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction == null) return;
        await _transaction.RollbackAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
