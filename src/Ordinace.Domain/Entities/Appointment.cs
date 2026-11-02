using Ordinace.Domain.Enums;

namespace Ordinace.Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public Guid WorkplaceId { get; set; }
    public Workplace Workplace { get; set; } = null!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;
    public string? ReasonForVisit { get; set; }
    public string? DoctorNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<AppointmentProcedure> Procedures { get; set; } = new List<AppointmentProcedure>();
}
