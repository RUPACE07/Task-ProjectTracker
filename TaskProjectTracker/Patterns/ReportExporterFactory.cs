using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Reports;

namespace TaskProjectTracker.Patterns;

/// <summary>
/// FACTORY pattern: callers ask for a format by name ("txt" or "csv") and get back an object that
/// implements IReportExporter. The caller never uses "new TxtReportExporter()" itself.
/// </summary>
public static class ReportExporterFactory
{
    public static IReportExporter Create(string format)
    {
        switch ((format ?? "").Trim().ToLower())
        {
            case "txt":
                Logger.GetInstance().Log("Created report exporter: txt");
                return new TxtReportExporter();

            case "csv":
                Logger.GetInstance().Log("Created report exporter: csv");
                return new CsvReportExporter();

            default:
                throw new ArgumentException($"Unsupported report format '{format}'. Use txt or csv.");
        }
    }
}
