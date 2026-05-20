using GameReportSystem.Adapters;
using GameReportSystem.Enums;
using GameReportSystem.External;
using GameReportSystem.Facades;
using GameReportSystem.Factory;
using GameReportSystem.Models;

namespace GameReportSystem;

class Program
{
    static void Main(string[] args)
    {
        string name = Console.ReadLine();
        int level = Int32.Parse(Console.ReadLine());
        string characterClass = Console.ReadLine();
        int gold = Int32.Parse(Console.ReadLine());
        int achievementsCount = int.Parse(Console.ReadLine());
        Player player = new Player
        {
            Name = name,
            Level = level,
            CharacterClass = characterClass,
            Gold = gold,
            AchievementsCount = achievementsCount
        };

        var factory = new ReportStrategyFactory();

        var externalSaver = new ExternalFileSaver();
        var saverAdapter = new FileSaverAdapter(externalSaver);

        var facade = new ReportFacade(factory, saverAdapter);
        
        facade.GenerateAndSave(player, ReportType.Text);
        
        Console.WriteLine();
        
        facade.GenerateAndSave(player, ReportType.Json);
        
        Console.WriteLine();
        
        facade.GenerateAndSave(player, ReportType.Csv);
        
        Console.WriteLine();
    }
}