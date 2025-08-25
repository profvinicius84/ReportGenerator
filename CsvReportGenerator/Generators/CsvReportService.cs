using System.Data;
using System.Globalization;
using System.Text.Json;
using CsvReportGenerator.Parameters;
using CsvReportGenerator.Storage;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Serviço para geração e salvamento de relatórios CSV com base em parâmetros e configuração.
/// </summary>
public sealed class CsvReportService
{
    /// <summary>
    /// Gera e salva um relatório CSV a partir de uma lista de objetos.
    /// </summary>
    public void GenerateAndSaveFromList<T>(IEnumerable<T> data, CsvReportParameters parameters, CsvReportStorageConfig storageConfig)
    {
        var csv = GenerateCsvFromList(data, parameters);
        SaveCsv(csv, storageConfig.StoragePath);
    }

    /// <summary>
    /// Gera e salva um relatório CSV a partir de um DataTable.
    /// </summary>
    public void GenerateAndSaveFromDataTable(DataTable table, CsvReportParameters parameters, CsvReportStorageConfig storageConfig)
    {
        var csv = GenerateCsvFromDataTable(table, parameters);
        SaveCsv(csv, storageConfig.StoragePath);
    }

    /// <summary>
    /// Gera e salva um relatório CSV a partir de uma string JSON.
    /// </summary>
    public void GenerateAndSaveFromJson(string json, CsvReportParameters parameters, CsvReportStorageConfig storageConfig)
    {
        var csv = GenerateCsvFromJson(json, parameters);
        SaveCsv(csv, storageConfig.StoragePath);
    }

    private string GenerateCsvFromList<T>(IEnumerable<T> data, CsvReportParameters parameters)
    {
        var columns = parameters.Columns;
        var properties = typeof(T).GetProperties().Where(p => columns.Any(c => c.Name == p.Name)).ToList();
        using var writer = new StringWriter();

        // Cabeçalho
        writer.WriteLine(string.Join(",", columns.Select(c => c.Label ?? c.Name)));

        // Linhas
        foreach (var item in data)
        {
            var values = columns.Select(col =>
            {
                var prop = properties.FirstOrDefault(p => p.Name == col.Name);
                var value = prop?.GetValue(item);
                return FormatValue(value, col.Format);
            });
            writer.WriteLine(string.Join(",", values));
        }

        // Totalização
        if (parameters.ShowTotal)
            writer.WriteLine(GenerateTotalLineFromList(data, columns));

        return writer.ToString();
    }

    private string GenerateCsvFromDataTable(DataTable table, CsvReportParameters parameters)
    {
        var columns = parameters.Columns;
        using var writer = new StringWriter();

        // Cabeçalho
        writer.WriteLine(string.Join(",", columns.Select(c => c.Label ?? c.Name)));

        // Linhas
        foreach (DataRow row in table.Rows)
        {
            var values = columns.Select(col =>
            {
                var value = row[col.Name];
                return FormatValue(value, col.Format);
            });
            writer.WriteLine(string.Join(",", values));
        }

        // Totalização
        if (parameters.ShowTotal)
            writer.WriteLine(GenerateTotalLineFromDataTable(table, columns));

        return writer.ToString();
    }

    private string GenerateCsvFromJson(string json, CsvReportParameters parameters)
    {
        var columns = parameters.Columns;
        var jsonData = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);
        using var writer = new StringWriter();

        // Cabeçalho
        writer.WriteLine(string.Join(",", columns.Select(c => c.Label ?? c.Name)));

        // Linhas
        if (jsonData != null)
        {
            foreach (var record in jsonData)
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
                writer.WriteLine(GenerateTotalLineFromJson(jsonData, columns));
        }

        return writer.ToString();
    }

    private string FormatValue(object? value, string format)
    {
        if (value == null) return string.Empty;
        if (string.IsNullOrEmpty(format)) return value.ToString();
        if (value is IFormattable formattable)
            return formattable.ToString(format, CultureInfo.InvariantCulture);
        return value.ToString();
    }

    private string GenerateTotalLineFromList<T>(IEnumerable<T> data, List<ReportColumn> columns)
    {
        var properties = typeof(T).GetProperties();
        var totals = columns.Select(col =>
        {
            if (col.IsAggregatable)
            {
                var prop = properties.FirstOrDefault(p => p.Name == col.Name);
                if (prop != null && data.Any())
                {
                    var sum = data.Select(item => prop.GetValue(item)).Where(v => v is IConvertible).Sum(v => Convert.ToDouble(v));
                    return sum.ToString("N2", CultureInfo.InvariantCulture);
                }
            }
            return string.Empty;
        });
        return "Total," + string.Join(",", totals);
    }

    private string GenerateTotalLineFromDataTable(DataTable table, List<ReportColumn> columns)
    {
        var totals = columns.Select(col =>
        {
            if (col.IsAggregatable && table.Columns.Contains(col.Name))
            {
                var sum = table.AsEnumerable().Select(row => row[col.Name]).Where(v => v is IConvertible).Sum(v => Convert.ToDouble(v));
                return sum.ToString("N2", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        });
        return "Total," + string.Join(",", totals);
    }

    private string GenerateTotalLineFromJson(List<Dictionary<string, object>> jsonData, List<ReportColumn> columns)
    {
        var totals = columns.Select(col =>
        {
            if (col.IsAggregatable)
            {
                var sum = jsonData.Select(rec => rec.TryGetValue(col.Name, out var v) && v is IConvertible ? Convert.ToDouble(v) : 0).Sum();
                return sum.ToString("N2", CultureInfo.InvariantCulture);
            }
            return string.Empty;
        });
        return "Total," + string.Join(",", totals);
    }

    private void SaveCsv(string csvContent, string filePath)
    {
        File.WriteAllText(filePath, csvContent);
    }
}
