namespace Ordinace.Domain.Entities;

public class DoctorWorkingHours
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public Guid WorkplaceId { get; set; }
    public Workplace Workplace { get; set; } = null!;

    /// <summary>
    /// ISO day of week: 1 = Monday ... 7 = Sunday
    /// </summary>
    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public DateOnly ValidFrom { get; set; } = new DateOnly(2026, 1, 1);
    public DateOnly? ValidTo { get; set; }
}
