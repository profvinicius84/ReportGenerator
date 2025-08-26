namespace ReportGenerator;

public interface IReportGenerator
{
    // Dados de entrada
    List<Dictionary<string, string>> InputData { get; set; }

    // Cabeçalho do relatório (texto livre)
    string? Title { get; set; }
    List<string> ReportHeaderLines { get; }

    // Rodapé do relatório (texto livre)
    List<string> ReportFooterLines { get; }

    // Incluir ou não a linha com nomes de colunas
    bool IncludeColumnHeaderRow { get; set; }

    // Saídas
    string GenerateReport();
    string GenerateReport(string filePath);
}