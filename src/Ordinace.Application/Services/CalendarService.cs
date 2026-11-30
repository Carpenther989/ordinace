using Ordinace.Application.DTOs;
using Ordinace.Application.Interfaces.Repositories;
using Ordinace.Application.Interfaces.Services;
using Ordinace.Application.Validators;
using Ordinace.Domain.Entities;
using Ordinace.Domain.Enums;

namespace Ordinace.Application.Services;

public class CalendarService : ICalendarService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public CalendarService(IDoctorRepository doctorRepository, IAppointmentRepository appointmentRepository)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<List<CalendarSlotDto>> GetWeeklyCalendarSlotsAsync(
        Guid doctorId,
        DateOnly weekStartDate,
        int slotDurationMinutes = 15,
        CancellationToken ct = default)
    {
        if (slotDurationMinutes < 5 || slotDurationMinutes % 5 != 0)
        {
            slotDurationMinutes = 15;
        }

        var weekStart = weekStartDate.ToDateTime(TimeOnly.MinValue);
        var weekEnd = weekStart.AddDays(7);

        var workingHours = await _doctorRepository.GetWorkingHoursByDoctorAsync(doctorId, ct);
        var absences = await _doctorRepository.GetAbsencesByDoctorAsync(doctorId, weekStart, weekEnd, ct);
        var appointments = await _appointmentRepository.GetAppointmentsForCalendarAsync(doctorId, weekStart, weekEnd, ct);

        var plannedAppointments = appointments.Where(a => a.Status == AppointmentStatus.Planned).ToList();
        var slots = new List<CalendarSlotDto>();

        // Generate for 5 working days (Monday - Friday)
        for (int dayIndex = 0; dayIndex < 5; dayIndex++)
        {
            var currentDay = weekStartDate.AddDays(dayIndex);
            var currentDate = currentDay.ToDateTime(TimeOnly.MinValue);
            var isoDay = currentDay.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)currentDay.DayOfWeek;

            var daySchedules = workingHours
                .Where(wh => wh.DayOfWeek == isoDay &&
                             wh.ValidFrom <= currentDay &&
                             (!wh.ValidTo.HasValue || wh.ValidTo.Value >= currentDay))
                .OrderBy(wh => wh.StartTime)
                .ToList();

            // Default display span for receptionist: 07:00 to 18:00
            var dayStart = currentDate.AddHours(7);
            var dayEnd = currentDate.AddHours(18);

            var currentTime = dayStart;
            while (currentTime < dayEnd)
            {
                var slotEnd = currentTime.AddMinutes(slotDurationMinutes);
                var timeOnlyStart = TimeOnly.FromDateTime(currentTime);
                var timeOnlyEnd = TimeOnly.FromDateTime(slotEnd);

                // Check 1: Doctor Absence
                var isAbsent = absences.Any(a =>
                    AppointmentOverlapValidator.DoIntervalsOverlap(currentTime, slotEnd, a.StartTime, a.EndTime));

                if (isAbsent)
                {
                    slots.Add(new CalendarSlotDto(
                        currentTime,
                        slotEnd,
                        SlotState.DoctorAbsent,
                        null,
                        null,
                        null,
                        "Lékař nepřítomen (nemoc/dovolená)"
                    ));
                    currentTime = slotEnd;
                    continue;
                }

                // Check 2: Working hours
                var isWithinHours = daySchedules.Any(wh =>
                    timeOnlyStart >= wh.StartTime && timeOnlyEnd <= wh.EndTime);

                if (!isWithinHours)
                {
                    slots.Add(new CalendarSlotDto(
                        currentTime,
                        slotEnd,
                        SlotState.OutsideWorkingHours,
                        null,
                        null,
                        null,
                        "Mimo ordinační hodiny"
                    ));
                    currentTime = slotEnd;
                    continue;
                }

                // Check 3: Existing appointments (all overlapping within this slot)
                var overlappingAppointments = plannedAppointments
                    .Where(a => AppointmentOverlapValidator.DoIntervalsOverlap(currentTime, slotEnd, a.StartTime, a.EndTime))
                    .OrderBy(a => a.StartTime)
                    .ToList();

                if (overlappingAppointments.Count > 0)
                {
                    var firstApp = overlappingAppointments[0];
                    var appItems = overlappingAppointments.Select(a => new CalendarAppointmentItemDto(
                        a.Id,
                        a.StartTime,
                        a.EndTime,
                        a.Patient?.FullName ?? "Objednaný pacient",
                        a.Patient?.Phone ?? string.Empty,
                        a.ReasonForVisit
                    )).ToList();

                    slots.Add(new CalendarSlotDto(
                        currentTime,
                        slotEnd,
                        SlotState.Occupied,
                        firstApp.Id,
                        firstApp.Patient?.FullName ?? "Objednaný pacient",
                        firstApp.Patient?.Phone ?? string.Empty,
                        firstApp.ReasonForVisit,
                        firstApp.StartTime,
                        firstApp.EndTime,
                        appItems
                    ));
                }
                else
                {
                    slots.Add(new CalendarSlotDto(
                        currentTime,
                        slotEnd,
                        SlotState.Available,
                        null,
                        null,
                        null,
                        null
                    ));
                }

                currentTime = slotEnd;
            }
        }

        return slots;
    }

    public async Task<CalendarSlotDto?> FindNearestAvailableSlotAsync(
        Guid doctorId,
        DateTime fromDateTime,
        int durationMinutes = 15,
        bool? morningOnly = null,
        CancellationToken ct = default)
    {
        if (durationMinutes < 5) durationMinutes = 15;

        // Search up to 30 days ahead
        var searchDate = fromDateTime.Date < DateTime.Today ? DateTime.Today : fromDateTime.Date;
        var maxSearchDate = searchDate.AddDays(30);

        var workingHours = await _doctorRepository.GetWorkingHoursByDoctorAsync(doctorId, ct);

        while (searchDate <= maxSearchDate)
        {
            var dayOfWeek = searchDate.DayOfWeek;
            if (dayOfWeek != DayOfWeek.Saturday && dayOfWeek != DayOfWeek.Sunday)
            {
                var dateOnly = DateOnly.FromDateTime(searchDate);
                var isoDay = dayOfWeek == DayOfWeek.Sunday ? 7 : (int)dayOfWeek;

                var schedules = workingHours
                    .Where(wh => wh.DayOfWeek == isoDay &&
                                 wh.ValidFrom <= dateOnly &&
                                 (!wh.ValidTo.HasValue || wh.ValidTo.Value >= dateOnly))
                    .OrderBy(wh => wh.StartTime)
                    .ToList();

                if (schedules.Count > 0)
                {
                    var dayStart = searchDate.Date;
                    var dayEnd = searchDate.Date.AddDays(1);

                    var absences = await _doctorRepository.GetAbsencesByDoctorAsync(doctorId, dayStart, dayEnd, ct);
                    var appointments = await _appointmentRepository.GetPlannedOverlappingAppointmentsAsync(doctorId, dayStart, dayEnd, null, ct);

                    foreach (var schedule in schedules)
                    {
                        var slotCursor = searchDate.Date.Add(schedule.StartTime.ToTimeSpan());
                        var scheduleEnd = searchDate.Date.Add(schedule.EndTime.ToTimeSpan());

                        if (slotCursor < fromDateTime)
                        {
                            slotCursor = fromDateTime;
                            // Round up to 5-min raster
                            var remainder = slotCursor.Minute % 5;
                            if (remainder != 0 || slotCursor.Second != 0)
                            {
                                slotCursor = slotCursor.AddMinutes(5 - remainder).AddSeconds(-slotCursor.Second);
                            }
                        }

                        while (slotCursor.AddMinutes(durationMinutes) <= scheduleEnd)
                        {
                            var slotEnd = slotCursor.AddMinutes(durationMinutes);

                            // Optional filter: morning (before 12:00) vs afternoon (12:00 and later)
                            if (morningOnly.HasValue)
                            {
                                if (morningOnly.Value && slotCursor.Hour >= 12)
                                {
                                    break;
                                }
                                if (!morningOnly.Value && slotCursor.Hour < 12)
                                {
                                    slotCursor = slotCursor.AddMinutes(5);
                                    continue;
                                }
                            }

                            var hasAbsence = absences.Any(a =>
                                AppointmentOverlapValidator.DoIntervalsOverlap(slotCursor, slotEnd, a.StartTime, a.EndTime));

                            var hasCollision = appointments.Any(a =>
                                AppointmentOverlapValidator.DoIntervalsOverlap(slotCursor, slotEnd, a.StartTime, a.EndTime));

                            if (!hasAbsence && !hasCollision)
                            {
                                return new CalendarSlotDto(
                                    DateTime.SpecifyKind(slotCursor, DateTimeKind.Unspecified),
                                    DateTime.SpecifyKind(slotEnd, DateTimeKind.Unspecified),
                                    SlotState.Available,
                                    null,
                                    null,
                                    null,
                                    null
                                );
                            }

                            slotCursor = slotCursor.AddMinutes(5);
                        }
                    }
                }
            }

            searchDate = searchDate.AddDays(1);
        }

        return null;
    }
}
