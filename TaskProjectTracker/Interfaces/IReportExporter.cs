using TaskProjectTracker.Reports;

namespace TaskProjectTracker.Interfaces;

/// <summary>Writes a report in one file format. Implemented by the TXT and CSV exporters.</summary>
public interface IReportExporter
{
    string FormatName { get; }

    string FileExtension { get; }

    void Export(string filePath, ReportData data);
}
