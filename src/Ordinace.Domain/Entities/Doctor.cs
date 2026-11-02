namespace Ordinace.Domain.Entities;

public class Doctor
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Title { get; set; } = "MUDr.";
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ColorCode { get; set; } = "#3b82f6"; // Hex color for calendar distinction
    public bool IsActive { get; set; } = true;

    public string FullNameWithTitle => string.IsNullOrWhiteSpace(Title)
        ? $"{FirstName} {LastName}"
        : $"{Title} {FirstName} {LastName}";

    public ICollection<DoctorWorkingHours> WorkingHours { get; set; } = new List<DoctorWorkingHours>();
    public ICollection<DoctorAbsence> Absences { get; set; } = new List<DoctorAbsence>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<CancelledAppointment> CancelledAppointments { get; set; } = new List<CancelledAppointment>();
}
