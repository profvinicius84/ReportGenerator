namespace CsvReportGenerator.Generators;

/// <summary>
/// Gerador de relatório CSV a partir de um arquivo já existente.
/// </summary>
public sealed class FileCsvReportGenerator : CsvReportGeneratorBase
{
    private readonly string _filePath;

    /// <summary>
    /// Inicializa o gerador com o caminho do arquivo.
    /// </summary>
    /// <param name="filePath">Caminho do arquivo CSV.</param>
    public FileCsvReportGenerator(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Converte os dados do arquivo CSV em formato tabular.
    /// </summary>
    /// <returns>Dados tabulares extraídos do arquivo CSV.</returns>
    public override TabularData ConvertToTabularData()
    {
        if (!System.IO.File.Exists(_filePath))
            throw new FileNotFoundException("Arquivo não encontrado.", _filePath);

        var lines = System.IO.File.ReadAllLines(_filePath);
        var headers = lines.First().Split(',');
        var rows = lines.Skip(1).Select(line => line.Split(','));

        var tabularData = new TabularData
        {
            Rows = rows.Select(row => headers.Zip(row, (header, value) => new { header, value })
                                             .ToDictionary(x => x.header, x => (object)x.value))
                       .ToList()
        };

        return tabularData;
    }
}
