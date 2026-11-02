namespace Ordinace.Application.Validators;

public static class AppointmentOverlapValidator
{
    /// <summary>
    /// Checks whether two half-open time intervals [start1, end1) and [start2, end2) overlap.
    /// Mathematically: max(start1, start2) &lt; min(end1, end2) &lt;=&gt; start1 &lt; end2 &amp;&amp; start2 &lt; end1.
    /// </summary>
    public static bool DoIntervalsOverlap(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
    {
        if (start1 >= end1 || start2 >= end2)
        {
            throw new ArgumentException("Start time must be strictly before end time.");
        }

        return start1 < end2 && start2 < end1;
    }

    /// <summary>
    /// Validates whether a time span is aligned with the required 5-minute atomic raster.
    /// </summary>
    public static bool IsAlignedToMinutes(DateTime dateTime, int minuteGrid = 5)
    {
        return dateTime.Minute % minuteGrid == 0 && dateTime.Second == 0 && dateTime.Millisecond == 0;
    }
}
