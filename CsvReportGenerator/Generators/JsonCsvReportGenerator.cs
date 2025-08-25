using System.Text.Json;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Extrator de dados tabulares a partir de dados em formato JSON.
/// </summary>
public class JsonCsvReportGenerator
{
    private readonly string _json;

    /// <summary>
    /// Inicializa o extrator com a string JSON.
    /// </summary>
    /// <param name="json">Dados em formato JSON.</param>
    public JsonCsvReportGenerator(string json)
    {
        _json = json;
    }

    /// <summary>
    /// Extrai os dados do JSON em formato comum.
    /// </summary>
    /// <returns>Lista somente leitura de dicionários representando as linhas.</returns>
    public IReadOnlyList<Dictionary<string, object>> ExtractData()
    {
        var jsonData = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(_json);
        if (jsonData == null)
            return new List<Dictionary<string, object>>();
        return jsonData;
    }
}
