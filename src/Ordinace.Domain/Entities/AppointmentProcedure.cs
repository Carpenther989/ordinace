namespace Ordinace.Domain.Entities;

public class AppointmentProcedure
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;

    public Guid ProcedureId { get; set; }
    public MedicalProcedure Procedure { get; set; } = null!;

    public int Count { get; set; } = 1;
    public int PointsPerUnit { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public int TotalPoints => Count * PointsPerUnit;
}
