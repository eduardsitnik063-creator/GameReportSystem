using GameReportSystem.Models;
using System.Text.Json;

namespace GameReportSystem.Strategies;

public class JsonReportStrategy : IReportStrategy
{
    public string Generate(Player player)
    {
        return JsonSerializer.Serialize(player, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}