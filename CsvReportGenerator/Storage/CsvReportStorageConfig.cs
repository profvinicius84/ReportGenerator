namespace CsvReportGenerator.Storage;

/// <summary>
/// Implementação da configuração de armazenamento de arquivos e credenciais.
/// </summary>
public class CsvReportStorageConfig 
{
    public string StoragePath { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? ConnectionString { get; set; }
}
