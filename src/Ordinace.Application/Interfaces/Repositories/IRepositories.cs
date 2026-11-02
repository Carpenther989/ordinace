using Ordinace.Domain.Entities;

namespace Ordinace.Application.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Patient?> GetByInsuranceIdAsync(string insuranceId, CancellationToken ct = default);
    Task<List<Patient>> SearchAsync(string query, int limit = 20, CancellationToken ct = default);
    Task<bool> ExistsWithInsuranceIdAsync(string insuranceId, Guid? excludePatientId = null, CancellationToken ct = default);
    Task<List<Patient>> FindPotentialDuplicatesAsync(string lastName, string phone, Guid? excludePatientId = null, CancellationToken ct = default);
    Task AddAsync(Patient patient, CancellationToken ct = default);
    void Update(Patient patient);
}

public interface IDoctorRepository
{
    Task<List<Doctor>> GetAllActiveAsync(CancellationToken ct = default);
    Task<Doctor?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<DoctorWorkingHours>> GetWorkingHoursByDoctorAsync(Guid doctorId, CancellationToken ct = default);
    Task<List<DoctorAbsence>> GetAbsencesByDoctorAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default);
    Task AddAbsenceAsync(DoctorAbsence absence, CancellationToken ct = default);
}

public interface IWorkplaceRepository
{
    Task<List<Workplace>> GetAllActiveAsync(CancellationToken ct = default);
    Task<Workplace?> GetDefaultWorkplaceAsync(CancellationToken ct = default);
}

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Appointment?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<List<Appointment>> GetPlannedOverlappingAppointmentsAsync(Guid doctorId, DateTime startTime, DateTime endTime, Guid? excludeAppointmentId = null, CancellationToken ct = default);
    Task<List<Appointment>> GetAppointmentsForCalendarAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<List<Appointment>> GetDoctorAppointmentsInIntervalAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct = default);
    Task AddAsync(Appointment appointment, CancellationToken ct = default);
    void Remove(Appointment appointment);
    Task AddCancelledAppointmentAsync(CancelledAppointment cancelledAppointment, CancellationToken ct = default);
    Task<List<CancelledAppointment>> GetCancelledAppointmentsAsync(int year, CancellationToken ct = default);
    Task<List<CancelledAppointment>> GetCancelledAppointmentsByPatientAsync(string insuranceId, CancellationToken ct = default);
}

public interface IProcedureRepository
{
    Task<List<MedicalProcedure>> GetAllActiveAsync(CancellationToken ct = default);
    Task<MedicalProcedure?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<MedicalProcedure?> GetByCodeAsync(string code, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
