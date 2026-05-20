using GameReportSystem.Models;

namespace GameReportSystem.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    public string Generate(Player player)
    {
        return $@"Name, Level, Class, Gold, Achievements 
{player.Name}, {player.Level}, {player.CharacterClass}, {player.Gold}, {player.AchievementsCount}";
    }
}