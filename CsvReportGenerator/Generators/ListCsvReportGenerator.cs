namespace CsvReportGenerator.Generators;

/// <summary>
/// Gerador de relatório CSV a partir de uma lista de objetos.
/// </summary>
/// <typeparam name="T">Tipo dos objetos da lista.</typeparam>
public sealed class ListCsvReportGenerator<T> : CsvReportGeneratorBase
{
    private readonly IEnumerable<T> _data;

    /// <summary>
    /// Inicializa o gerador com a fonte de dados.
    /// </summary>
    /// <param name="data">Lista de objetos para o relatório.</param>
    public ListCsvReportGenerator(IEnumerable<T> data)
    {
        _data = data;
    }

    /// <summary>
    /// Converte os dados da lista em formato tabular.
    /// </summary>
    /// <returns>Dados tabulares extraídos da lista.</returns>
    public override TabularData ConvertToTabularData()
    {
        var properties = typeof(T).GetProperties();
        var rows = _data.Select(item =>
        {
            var dict = new Dictionary<string, object>();
            foreach (var prop in properties)
            {
                dict[prop.Name] = prop.GetValue(item);
            }
            return dict;
        }).ToList();

        return new TabularData { Rows = rows };
    }
}
