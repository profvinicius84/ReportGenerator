using CsvReportGenerator.Parameters;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Interface para geradores de relatórios CSV.
/// Define o método para converter dados em formato tabular.
/// </summary>
public interface ICsvReportGenerator
{
    /// <summary>
    /// Converte os dados em formato tabular.
    /// </summary>
    /// <returns>Dados tabulares convertidos.</returns>
    TabularData ConvertToTabularData();

    /// <summary>
    /// Gera o relatório em formato CSV e retorna o caminho do arquivo gerado.
    /// </summary>
    /// <param name="parameters">Parâmetros do relatório.</param>
    /// <param name="outputPath">Caminho onde o arquivo CSV será salvo.</param>
    /// <returns>Caminho do arquivo CSV gerado.</returns>
    string GenerateCsv(CsvReportParameters parameters, string outputPath);
}
