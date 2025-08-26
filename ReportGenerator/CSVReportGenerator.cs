using System.Text;

namespace ReportGenerator;

public sealed class CsvReportGenerator : IReportGenerator
{
    public List<Dictionary<string, string>> InputData { get; set; } = new();

    public string? Title { get; set; }
    public List<string> ReportHeaderLines { get; } = new();
    public List<string> ReportFooterLines { get; } = new();

    public bool IncludeColumnHeaderRow { get; set; } = true;

    // CSV específico
    public char Delimiter { get; set; } = ',';

    public string GenerateReport()
    {
        var sb = new StringBuilder();

        // (A) Cabeçalho do relatório
        if (!string.IsNullOrWhiteSpace(Title))
            sb.AppendLine($"# {Title}");

        foreach (var h in ReportHeaderLines)
            sb.AppendLine($"# {h}");

        if (!string.IsNullOrWhiteSpace(Title) || ReportHeaderLines.Count > 0)
            sb.AppendLine();

        // (B) Linha de nomes das colunas
        if (IncludeColumnHeaderRow && InputData.Count > 0)
        {
            sb.AppendLine(string.Join(Delimiter, InputData[0].Keys));
        }

        // (C) Linhas de dados
        foreach (var row in InputData)
        {
            sb.AppendLine(string.Join(Delimiter, row.Values));
        }

        // (D) Rodapé
        if (ReportFooterLines.Count > 0)
        {
            sb.AppendLine();
            foreach (var f in ReportFooterLines)
                sb.AppendLine($"# {f}");
        }

        return sb.ToString();
    }

    public string GenerateReport(string filePath)
    {
        var content = GenerateReport();

        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir!);

        File.WriteAllText(filePath, content, Encoding.UTF8);
        return Path.GetFullPath(filePath);
    }
}