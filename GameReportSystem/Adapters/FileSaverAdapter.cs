using GameReportSystem.External;

namespace GameReportSystem.Adapters;

public class FileSaverAdapter : IReportSaver
{
    private readonly ExternalFileSaver _externalFileSaver;

    public FileSaverAdapter(ExternalFileSaver externalFileSaver)
    {
        _externalFileSaver = externalFileSaver;
    }

    public void Save(string content)
    {
        _externalFileSaver.SaveToFile(content);
    }
}