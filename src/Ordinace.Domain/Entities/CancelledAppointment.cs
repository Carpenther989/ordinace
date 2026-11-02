namespace Ordinace.Domain.Entities;

public class CancelledAppointment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? PatientId { get; set; }
    public Patient? Patient { get; set; }

    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public DateTime AppointmentDateTime { get; set; }
    public DateTime BookedAt { get; set; }
    public DateTime CancelledAt { get; set; } = DateTime.UtcNow;

    public string PatientFirstName { get; set; } = string.Empty;
    public string PatientLastName { get; set; } = string.Empty;
    public string PatientInsuranceId { get; set; } = string.Empty;
    public string? CancellationReason { get; set; }
}
