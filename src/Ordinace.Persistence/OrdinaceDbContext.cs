using Microsoft.EntityFrameworkCore;
using Ordinace.Domain.Entities;

namespace Ordinace.Persistence;

public class OrdinaceDbContext : DbContext
{
    public OrdinaceDbContext(DbContextOptions<OrdinaceDbContext> options) : base(options)
    {
    }

    public DbSet<Workplace> Workplaces => Set<Workplace>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorWorkingHours> DoctorWorkingHours => Set<DoctorWorkingHours>();
    public DbSet<DoctorAbsence> DoctorAbsences => Set<DoctorAbsence>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<CancelledAppointment> CancelledAppointments => Set<CancelledAppointment>();
    public DbSet<MedicalProcedure> MedicalProcedures => Set<MedicalProcedure>();
    public DbSet<AppointmentProcedure> AppointmentProcedures => Set<AppointmentProcedure>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure all DateTime properties to timestamp without time zone for local clinic timestamps
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetColumnType("timestamp without time zone");
                }
            }
        }

        // Workplace
        modelBuilder.Entity<Workplace>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(250).IsRequired();
        });

        // Doctor
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ColorCode).HasMaxLength(20).IsRequired();
        });

        // DoctorWorkingHours
        modelBuilder.Entity<DoctorWorkingHours>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.WorkingHours)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Workplace)
                .WithMany(w => w.WorkingHours)
                .HasForeignKey(e => e.WorkplaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.DoctorId, e.DayOfWeek });
        });

        // DoctorAbsence
        modelBuilder.Entity<DoctorAbsence>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).HasMaxLength(250).IsRequired();
            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.Absences)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.DoctorId, e.StartTime, e.EndTime });
        });

        // Patient
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InsuranceId).HasMaxLength(20).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.InsuranceCompanyCode).HasMaxLength(10).IsRequired();

            // Unique index on InsuranceId (Rodné číslo bez lomítka per ADR-04)
            entity.HasIndex(e => e.InsuranceId).IsUnique();

            // Fast lookup indexes for receptionist during phone calls
            entity.HasIndex(e => e.LastName);
            entity.HasIndex(e => e.Phone);

            // Soft-delete query filter
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Appointment
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReasonForVisit).HasMaxLength(500);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Workplace)
                .WithMany(w => w.Appointments)
                .HasForeignKey(e => e.WorkplaceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Overlap search index
            entity.HasIndex(e => new { e.DoctorId, e.Status, e.StartTime, e.EndTime });
        });

        // CancelledAppointment (dedicated ledger per ADR-03 & Alg. 8.5)
        modelBuilder.Entity<CancelledAppointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PatientFirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PatientLastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PatientInsuranceId).HasMaxLength(20).IsRequired();
            entity.Property(e => e.CancellationReason).HasMaxLength(500);

            entity.HasOne(e => e.Patient)
                .WithMany(p => p.CancelledAppointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.CancelledAppointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.PatientInsuranceId);
            entity.HasIndex(e => e.CancelledAt);
        });

        // MedicalProcedure
        modelBuilder.Entity<MedicalProcedure>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
        });

        // AppointmentProcedure (M:N join table with Count and PointsPerUnit snapshot)
        modelBuilder.Entity<AppointmentProcedure>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Appointment)
                .WithMany(a => a.Procedures)
                .HasForeignKey(e => e.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Procedure)
                .WithMany(p => p.AppointmentProcedures)
                .HasForeignKey(e => e.ProcedureId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.AppointmentId, e.ProcedureId });
        });
    }
}
