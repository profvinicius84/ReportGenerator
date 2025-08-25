namespace CsvReportGenerator.Storage;

/// <summary>
/// Interface para configuração de armazenamento de arquivos e credenciais.
/// </summary>
public interface ICsvReportStorageConfig
{
    /// <summary>
    /// Caminho de armazenamento dos arquivos.
    /// </summary>
    string StoragePath { get; }
    /// <summary>
    /// Nome de usuário para autenticação (opcional).
    /// </summary>
    string? UserName { get; }
    /// <summary>
    /// Senha para autenticação (opcional).
    /// </summary>
    string? Password { get; }
    /// <summary>
    /// String de conexão para armazenamento externo (opcional).
    /// </summary>
    string? ConnectionString { get; }
}