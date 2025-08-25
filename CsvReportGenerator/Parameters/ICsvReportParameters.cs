namespace CsvReportGenerator.Parameters;

/// <summary>
/// Interface para definição dos parâmetros do relatório CSV.
/// </summary>
public interface ICsvReportParameters
{
    /// <summary>
    /// Lista de colunas do relatório.
    /// </summary>
    List<ReportColumn> Columns { get; }
    /// <summary>
    /// Lista de colunas para agregação (totalização/subtotalização).
    /// </summary>
    List<string> AggregationColumns { get; }
    /// <summary>
    /// Indica se o relatório deve exibir o total geral.
    /// </summary>
    bool ShowTotal { get; }
    /// <summary>
    /// Indica se o relatório deve exibir subtotais.
    /// </summary>
    bool ShowSubtotal { get; }
}
