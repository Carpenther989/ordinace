using Ordinace.Application.DTOs;
using Ordinace.Domain.Entities;
using Xunit;

namespace Ordinace.UnitTests;

public class ReportCalculationTests
{
    [Fact]
    public void AppointmentProcedure_CalculatesTotalPointsCorrectly()
    {
        var ap = new AppointmentProcedure
        {
            Count = 3,
            PointsPerUnit = 85 // e.g. 3x vaccination
        };

        Assert.Equal(255, ap.TotalPoints);
    }

    [Fact]
    public void MonthlyReportDto_SummarizesPointsCorrectly()
    {
        var procedures = new List<ProcedureReportItemDto>
        {
            new("09511", "Komplexní vyšetření", 10, 550, 5500),
            new("09513", "Cílené vyšetření", 20, 220, 4400),
            new("09523", "Odběr krve", 15, 45, 675)
        };

        var totalPoints = procedures.Sum(p => p.TotalPoints);
        var report = new MonthlyReportDto(
            Guid.NewGuid(),
            "MUDr. Jana Hrubá",
            2026,
            11,
            totalPoints,
            30,
            procedures
        );

        Assert.Equal(10575, report.TotalPoints);
        Assert.Equal(3, report.Procedures.Count);
    }
}
