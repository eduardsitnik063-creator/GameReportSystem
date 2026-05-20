using GameReportSystem.Models;

namespace GameReportSystem.Strategies;

public class TextReportStrategy : IReportStrategy
{
    public string Generate(Player player)
    {
        return
            $@"Gracz: {player.Name}
            Poziom: {player.Level}
            Klasa: {player.CharacterClass}
            Złoto: {player.Gold}
            Osiądnięcia: {player.AchievementsCount}";

    }
}