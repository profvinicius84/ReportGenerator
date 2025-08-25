using System.Collections.Generic;

namespace CsvReportGenerator.Generators;

/// <summary>
/// Classe comum para representar dados tabulares convertidos de diferentes fontes.
/// </summary>
public class TabularData
{
    /// <summary>
    /// Dados tabulares representados como uma lista de dicionários.
    /// Cada dicionário representa uma linha, com chaves como nomes de colunas.
    /// </summary>
    public IReadOnlyList<Dictionary<string, object>> Rows { get; set; } = new List<Dictionary<string, object>>();
}