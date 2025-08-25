using System.Data;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Gerador de relatório CSV a partir de um DataTable.
/// </summary>
public sealed class DataTableCsvReportGenerator : CsvReportGeneratorBase
{
    private readonly DataTable _dataTable;

    /// <summary>
    /// Inicializa o gerador com o DataTable.
    /// </summary>
    /// <param name="dataTable">Fonte de dados DataTable.</param>
    public DataTableCsvReportGenerator(DataTable dataTable)
    {
        _dataTable = dataTable;
    }

    /// <summary>
    /// Converte os dados do DataTable em formato tabular.
    /// </summary>
    /// <returns>Dados tabulares extraídos do DataTable.</returns>
    public override TabularData ConvertToTabularData()
    {
        var rows = new List<Dictionary<string, object>>();
        foreach (DataRow row in _dataTable.Rows)
        {
            var dict = new Dictionary<string, object>();
            foreach (DataColumn col in _dataTable.Columns)
            {
                dict[col.ColumnName] = row[col];
            }
            rows.Add(dict);
        }

        return new TabularData { Rows = rows };
    }
}
