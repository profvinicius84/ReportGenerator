using System.Text;

namespace ReportGenerator;

public class CSVReportGenerator(List<Dictionary<string, string>> input) : IReportGenerator
{
    public List<Dictionary<string, string>> InputData { get; set; } = input;

    public string GenerateReport()
    {
        if ((InputData?.Count ?? 0) == 0)
            throw new InvalidOperationException("Input data is null or empty.");

        var report = new StringBuilder();

        var header = string.Join(';', InputData.First().Keys.ToList());

        report.AppendLine(header);

        foreach (var record in InputData)
        {
            var line = string.Join(';', record.Values.ToList());
            report.AppendLine(line);
        }

        File.WriteAllText("report.csv", report.ToString(), Encoding.UTF8);

        return Path.GetFullPath("report.csv"); ;
    }
}