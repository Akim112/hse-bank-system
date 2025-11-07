namespace BankHSE.Application.Services;

/// <summary>
/// Интерфейс для работы с файловой системой. Абстрагирует операции с файлами и путями.
/// </summary>
public interface IFileService
{
    bool FileExists(string filePath);
    string ReadAllText(string filePath);
    void WriteAllText(string filePath, string contents);
    string GetFullPath(string path);
    string Combine(string path1, string path2);
    bool IsPathRooted(string path);
    string GetExtension(string path);
    string GetCurrentDirectory();
}

