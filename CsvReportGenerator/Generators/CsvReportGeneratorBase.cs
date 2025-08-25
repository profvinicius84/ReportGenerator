using System.Globalization;
using CsvReportGenerator.Parameters;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Classe base para geração de relatórios CSV a partir de dados tabulares convertidos.
/// </summary>
public abstract class CsvReportGeneratorBase : ICsvReportGenerator
{
    /// <summary>
    /// Método abstrato para conversão de dados em formato tabular.
    /// </summary>
    /// <returns>Dados tabulares convertidos.</returns>
    public abstract TabularData ConvertToTabularData();

    /// <summary>
    /// Gera o relatório em formato CSV e retorna o caminho do arquivo gerado.
    /// </summary>
    /// <param name="parameters">Parâmetros do relatório.</param>
    /// <param name="outputPath">Caminho onde o arquivo CSV será salvo.</param>
    /// <returns>Caminho do arquivo CSV gerado.</returns>
    public string GenerateCsv(CsvReportParameters parameters, string outputPath)
    {
        var data = ConvertToTabularData();
        var columns = parameters.Columns;
        using var writer = new StreamWriter(outputPath);

        // Cabeçalho
        writer.WriteLine(string.Join(",", columns.Select(c => c.Label ?? c.Name)));

        // Linhas
        foreach (var record in data.Rows)
        {
            var values = columns.Select(col =>
            {
                record.TryGetValue(col.Name, out var value);
                return FormatValue(value, col.Format);
            });
            writer.WriteLine(string.Join(",", values));
        }

        // Totalização
        if (parameters.ShowTotal)
            writer.WriteLine(GenerateTotalLine(data.Rows, columns));

        return outputPath;
    }

    private static string FormatValue(object? value, string format)
    {
        if (value == null) return string.Empty;
        if (string.IsNullOrEmpty(format)) return value.ToString();
        if (value is IFormattable formattable)
            return formattable.ToString(format, CultureInfo.InvariantCulture);
        return value.ToString();
    }

    private static string GenerateTotalLine(IReadOnlyList<Dictionary<string, object>> data, List<ReportColumn> columns)
    {
        var totals = columns.Select(col =>
        {
            if (col.IsAggregatable)
            {
                var sum = data.Select(rec => rec.TryGetValue(col.Name, out var v) && v is IConvertible ? Convert.ToDouble(v) : 0).Sum();
                return sum.ToString("N2", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        });
        return "Total," + string.Join(",", totals);
    }
}
