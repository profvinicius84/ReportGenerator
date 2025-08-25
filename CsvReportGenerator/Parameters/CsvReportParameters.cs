namespace CsvReportGenerator.Parameters;

/// <summary>
/// Implementação dos parâmetros do relatório CSV.
/// </summary>
public class CsvReportParameters : ICsvReportParameters
{
    public List<ReportColumn> Columns { get; set; } = new();
    public List<string> AggregationColumns { get; set; } = new();
    public bool ShowTotal { get; set; } = false;
    public bool ShowSubtotal { get; set; } = false;
}
