namespace CsvReportGenerator.Parameters;

/// <summary>
/// Representa uma coluna do relatório, incluindo nome, etiqueta, formato e se pode ser agregada.
/// </summary>
public class ReportColumn
{
    /// <summary>
    /// Nome da coluna na fonte de dados.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Etiqueta de exibição da coluna.
    /// </summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>
    /// Formato de exibição dos dados (ex: "N2", "dd/MM/yyyy").
    /// </summary>
    public string Format { get; set; } = string.Empty;
    /// <summary>
    /// Indica se a coluna pode ser agregada (soma, contagem, etc.).
    /// </summary>
    public bool IsAggregatable { get; set; } = false;
}
