namespace CovidDashboard.Api.Models;

public class DataImportLog
{
    public int DataImportLogId { get; set; }

    public string? FileName { get; set; }
    public string? SourceType { get; set; }

    public DateTime ImportedAt { get; set; }

    public int TotalRecords { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Message { get; set; }
}
