using GameReportSystem.Models;

namespace GameReportSystem.Strategies;

public interface IReportStrategy
{
    string Generate(Player player);
}