using Ordinace.Application.Validators;
using Ordinace.Domain.Entities;
using Xunit;

namespace Ordinace.UnitTests;

public class AppointmentValidationTests
{
    [Theory]
    // Non-overlapping: interval 1 completely before interval 2
    [InlineData("2026-11-02 08:00", "2026-11-02 08:15", "2026-11-02 08:15", "2026-11-02 08:30", false)]
    // Non-overlapping: interval 1 completely after interval 2
    [InlineData("2026-11-02 09:00", "2026-11-02 09:30", "2026-11-02 08:30", "2026-11-02 09:00", false)]
    // Overlapping: exact same time
    [InlineData("2026-11-02 08:00", "2026-11-02 08:30", "2026-11-02 08:00", "2026-11-02 08:30", true)]
    // Overlapping: interval 1 starts inside interval 2
    [InlineData("2026-11-02 08:10", "2026-11-02 08:40", "2026-11-02 08:00", "2026-11-02 08:30", true)]
    // Overlapping: interval 2 starts inside interval 1
    [InlineData("2026-11-02 08:00", "2026-11-02 08:30", "2026-11-02 08:15", "2026-11-02 08:45", true)]
    // Overlapping: interval 1 contains interval 2
    [InlineData("2026-11-02 08:00", "2026-11-02 09:00", "2026-11-02 08:15", "2026-11-02 08:45", true)]
    // Overlapping: interval 2 contains interval 1
    [InlineData("2026-11-02 08:15", "2026-11-02 08:45", "2026-11-02 08:00", "2026-11-02 09:00", true)]
    public void DoIntervalsOverlap_EvaluatesCorrectly(string s1, string e1, string s2, string e2, bool expectedOverlap)
    {
        var start1 = DateTime.Parse(s1);
        var end1 = DateTime.Parse(e1);
        var start2 = DateTime.Parse(s2);
        var end2 = DateTime.Parse(e2);

        var actualOverlap = AppointmentOverlapValidator.DoIntervalsOverlap(start1, end1, start2, end2);

        Assert.Equal(expectedOverlap, actualOverlap);
    }

    [Theory]
    [InlineData("2026-11-02 08:00:00", true)]
    [InlineData("2026-11-02 08:05:00", true)]
    [InlineData("2026-11-02 08:15:00", true)]
    [InlineData("2026-11-02 08:03:00", false)]
    [InlineData("2026-11-02 08:17:00", false)]
    public void IsAlignedToMinutes_ValidatesFiveMinuteGrid(string dateTimeStr, bool expectedValid)
    {
        var dt = DateTime.Parse(dateTimeStr);
        var actual = AppointmentOverlapValidator.IsAlignedToMinutes(dt, 5);
        Assert.Equal(expectedValid, actual);
    }

    [Fact]
    public void ValidateAppointmentTime_RejectsOutsideWorkingHours()
    {
        var doctorId = Guid.NewGuid();
        var workingHours = new List<DoctorWorkingHours>
        {
            // Monday 08:00 - 13:00
            new()
            {
                DoctorId = doctorId,
                DayOfWeek = 1,
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(13, 0),
                ValidFrom = new DateOnly(2026, 1, 1)
            }
        };

        // Monday 2026-11-02 14:00 - 14:30 (after working hours)
        var start = new DateTime(2026, 11, 2, 14, 0, 0);
        var end = new DateTime(2026, 11, 2, 14, 30, 0);

        var (isValid, error) = DoctorWorkingHoursValidator.ValidateAppointmentTime(start, end, workingHours, Array.Empty<DoctorAbsence>());

        Assert.False(isValid);
        Assert.Contains("Čas rezervace spadá mimo platné ordinační hodiny", error);
    }

    [Fact]
    public void ValidateAppointmentTime_RejectsDoctorAbsence()
    {
        var doctorId = Guid.NewGuid();
        var workingHours = new List<DoctorWorkingHours>
        {
            new()
            {
                DoctorId = doctorId,
                DayOfWeek = 1,
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(13, 0),
                ValidFrom = new DateOnly(2026, 1, 1)
            }
        };

        var absences = new List<DoctorAbsence>
        {
            new()
            {
                DoctorId = doctorId,
                StartTime = new DateTime(2026, 11, 2, 9, 0, 0),
                EndTime = new DateTime(2026, 11, 2, 11, 0, 0),
                Reason = "Nemoc"
            }
        };

        // Attempt appointment at 09:30 - 10:00 during illness
        var start = new DateTime(2026, 11, 2, 9, 30, 0);
        var end = new DateTime(2026, 11, 2, 10, 0, 0);

        var (isValid, error) = DoctorWorkingHoursValidator.ValidateAppointmentTime(start, end, workingHours, absences);

        Assert.False(isValid);
        Assert.Contains("Lékař má v tomto čase evidovanou nepřítomnost", error);
    }

    [Fact]
    public void ValidateAppointmentTime_AcceptsValidSlot()
    {
        var doctorId = Guid.NewGuid();
        var workingHours = new List<DoctorWorkingHours>
        {
            new()
            {
                DoctorId = doctorId,
                DayOfWeek = 1,
                StartTime = new TimeOnly(8, 0),
                EndTime = new TimeOnly(13, 0),
                ValidFrom = new DateOnly(2026, 1, 1)
            }
        };

        // Monday 2026-11-02 08:15 - 08:30 (valid 15-minute slot)
        var start = new DateTime(2026, 11, 2, 8, 15, 0);
        var end = new DateTime(2026, 11, 2, 8, 30, 0);

        var (isValid, error) = DoctorWorkingHoursValidator.ValidateAppointmentTime(start, end, workingHours, Array.Empty<DoctorAbsence>());

        Assert.True(isValid);
        Assert.Null(error);
    }

    [Fact]
    public void ValidateAppointmentTime_AcceptsAfternoonSlot_DoctorEvaNovotna()
    {
        var doctorId = Guid.NewGuid();
        // MUDr. Eva Novotná: Pondělí 13:00 - 18:00
        var workingHours = new List<DoctorWorkingHours>
        {
            new()
            {
                DoctorId = doctorId,
                DayOfWeek = 1,
                StartTime = new TimeOnly(13, 0),
                EndTime = new TimeOnly(18, 0),
                ValidFrom = new DateOnly(2026, 1, 1)
            }
        };

        // Monday 2026-11-09 13:15 - 13:30 (valid 15-minute afternoon slot)
        var start = new DateTime(2026, 11, 9, 13, 15, 0);
        var end = new DateTime(2026, 11, 9, 13, 30, 0);

        var (isValid, error) = DoctorWorkingHoursValidator.ValidateAppointmentTime(start, end, workingHours, Array.Empty<DoctorAbsence>());

        Assert.True(isValid);
        Assert.Null(error);
    }
}
