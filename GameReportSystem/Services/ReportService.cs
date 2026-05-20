using GameReportSystem.Models;
using GameReportSystem.Strategies;

namespace GameReportSystem.Services;

public class ReportService
{
    private readonly IReportStrategy _strategy;

    public ReportService(IReportStrategy strategy)
    {
        _strategy = strategy;
    }

    public string GenerateReport(Player player)
    {
        return _strategy.Generate(player);
    }
}