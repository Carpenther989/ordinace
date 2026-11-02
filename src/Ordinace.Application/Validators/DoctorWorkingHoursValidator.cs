using Ordinace.Domain.Entities;

namespace Ordinace.Application.Validators;

public static class DoctorWorkingHoursValidator
{
    public static (bool IsValid, string? ErrorMessage) ValidateAppointmentTime(
        DateTime startTime,
        DateTime endTime,
        IEnumerable<DoctorWorkingHours> workingHours,
        IEnumerable<DoctorAbsence> absences)
    {
        if (startTime >= endTime)
        {
            return (false, "Čas začátku rezervace musí předcházet času konce.");
        }

        if (startTime.Date != endTime.Date)
        {
            return (false, "Rezervace nemůže přesahovat přes půlnoc do dalšího dne.");
        }

        if (!AppointmentOverlapValidator.IsAlignedToMinutes(startTime, 5) ||
            !AppointmentOverlapValidator.IsAlignedToMinutes(endTime, 5))
        {
            return (false, "Čas rezervace musí být zarovnán na násobky 5 minut.");
        }

        var durationMinutes = (endTime - startTime).TotalMinutes;
        if (durationMinutes < 5)
        {
            return (false, "Minimální délka rezervace je 5 minut.");
        }

        // Check if falls inside any doctor absence
        foreach (var absence in absences)
        {
            if (AppointmentOverlapValidator.DoIntervalsOverlap(startTime, endTime, absence.StartTime, absence.EndTime))
            {
                return (false, $"Lékař má v tomto čase evidovanou nepřítomnost ({absence.Reason}).");
            }
        }

        // ISO Day of week: 1 = Monday ... 7 = Sunday
        var isoDayOfWeek = startTime.DayOfWeek == System.DayOfWeek.Sunday ? 7 : (int)startTime.DayOfWeek;
        var startT = TimeOnly.FromDateTime(startTime);
        var endT = TimeOnly.FromDateTime(endTime);
        var appDate = DateOnly.FromDateTime(startTime);

        var matchingHours = workingHours
            .Where(wh => wh.DayOfWeek == isoDayOfWeek &&
                         wh.ValidFrom <= appDate &&
                         (!wh.ValidTo.HasValue || wh.ValidTo.Value >= appDate))
            .ToList();

        if (matchingHours.Count == 0)
        {
            return (false, "Lékař v tento den v ordinaci neordinuje.");
        }

        var fitsWithinSchedule = matchingHours.Any(wh => startT >= wh.StartTime && endT <= wh.EndTime);
        if (!fitsWithinSchedule)
        {
            return (false, "Čas rezervace spadá mimo platné ordinační hodiny lékaře.");
        }

        return (true, null);
    }
}
