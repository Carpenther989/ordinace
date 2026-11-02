namespace Ordinace.Domain.Entities;

public class Patient
{
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Unique insurance ID / Rodné číslo without slash
    /// </summary>
    public string InsuranceId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string InsuranceCompanyCode { get; set; } = "111"; // Default VZP
    public string? Note { get; set; }
    public bool IsDeleted { get; set; } = false; // Soft-delete per Rule 4
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<CancelledAppointment> CancelledAppointments { get; set; } = new List<CancelledAppointment>();
}
