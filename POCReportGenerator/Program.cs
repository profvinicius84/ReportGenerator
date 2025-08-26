using ReportGenerator;

var gen = new CsvReportGenerator
{
    Title = "Relatório de Pessoas",
    Delimiter = ';',
    IncludeColumnHeaderRow = true
};

gen.ReportHeaderLines.Add("Gerado em: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
gen.ReportFooterLines.Add("Fim do relatório");

// Dados
gen.InputData = new List<Dictionary<string, string>>
{
    new() { ["Nome"] = "Ana",   ["Idade"] = "34", ["Cidade"] = "São Paulo" },
    new() { ["Nome"] = "Bruno", ["Idade"] = "28", ["Cidade"] = "Rio de Janeiro" }
};

// Visualizar no console
Console.WriteLine(gen.GenerateReport());

// Salvar em arquivo
var path = gen.GenerateReport("out/pessoas.csv");
Console.WriteLine("Arquivo gerado em: " + path);
