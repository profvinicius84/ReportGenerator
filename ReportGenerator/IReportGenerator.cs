namespace ReportGenerator;

public interface IReportGenerator
{
    List<Dictionary<string, string>> InputData { get; set; }

    string GenerateReport();
}
