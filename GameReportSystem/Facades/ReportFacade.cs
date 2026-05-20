using GameReportSystem.Adapters;
using GameReportSystem.Enums;
using GameReportSystem.Factory;
using GameReportSystem.Models;
using GameReportSystem.Services;

namespace GameReportSystem.Facades;

public class ReportFacade
{
    private readonly ReportStrategyFactory _factory;
    private readonly IReportSaver _reportSaver;

    public ReportFacade(ReportStrategyFactory factory, IReportSaver reportSaver)
    {
        _factory = factory;
        _reportSaver = reportSaver;
    }

    public void GenerateAndSave(Player player, ReportType reportType)
    {
        var strategy = _factory.CreateStrategy(reportType);

        var reportService = new ReportService(strategy);

        string report = reportService.GenerateReport(player);
        
        _reportSaver.Save(report);
    }
}